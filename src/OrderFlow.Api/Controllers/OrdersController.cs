using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Orders.Commands.CancelOrder;
using OrderFlow.Application.Orders.Commands.CompleteOrder;
using OrderFlow.Application.Orders.Commands.CreateOrder;
using OrderFlow.Application.Orders.Commands.ShipOrder;
using OrderFlow.Application.Orders.Commands.StartProcessing;
using OrderFlow.Application.Orders.DTOs;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public OrdersController(IMediator mediator, IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _db = db;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Creates an order and reserves stock atomically. Two concurrent requests for the
    /// last unit of a product: exactly one succeeds with 201, the other gets 409 Conflict
    /// through the global exception middleware.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var command = new CreateOrderCommand(RequireCurrentUserId(), request.Items);
        var order = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDetailsDto>> GetById(Guid id, CancellationToken ct)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.Items)
            .Include(o => o.History)
            .FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException($"Order '{id}' not found.");

        await EnsureCanAccessOrderAsync(order.CustomerId, ct);

        var customer = await _db.Customers.AsNoTracking().FirstAsync(c => c.Id == order.CustomerId, ct);
        var user = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == customer.UserId, ct);

        return Ok(ToDetailsDto(order, user.Email));
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] OrderStatus? status = null,
        [FromQuery] Guid? customerId = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        CancellationToken ct = default)
    {
        var query = _db.Orders.AsQueryable();

        if (_currentUser.Role == UserRole.Customer)
        {
            var currentUserId = RequireCurrentUserId();
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.UserId == currentUserId, ct)
                ?? throw new KeyNotFoundException("Current customer profile was not found.");
            query = query.Where(o => o.CustomerId == customer.Id);
        }
        else if (customerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == customerId.Value);
        }

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);
        if (fromUtc.HasValue)
            query = query.Where(o => o.CreatedAtUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(o => o.CreatedAtUtc <= toUtc.Value);

        var orders = await query
            .AsNoTracking()
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        return Ok(orders.Select(o => new
        {
            o.Id,
            o.CustomerId,
            o.Status,
            TotalAmount = o.TotalAmount.Amount,
            o.CreatedAtUtc
        }));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Customer,WarehouseEmployee,Administrator")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new KeyNotFoundException($"Order '{id}' not found.");
        await EnsureCanAccessOrderAsync(order.CustomerId, ct);

        await _mediator.Send(new CancelOrderCommand(id, RequireCurrentUserId()), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/processing")]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<IActionResult> StartProcessing(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new StartProcessingCommand(id, RequireCurrentUserId()), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/ship")]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<IActionResult> Ship(Guid id, CancellationToken ct)
    {
        var shipment = await _mediator.Send(new ShipOrderCommand(id, RequireCurrentUserId()), ct);
        return Ok(shipment);
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Policy = "CanManageWarehouse")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new CompleteOrderCommand(id, RequireCurrentUserId()), ct);
        return NoContent();
    }

    private Guid RequireCurrentUserId()
        => _currentUser.UserId ?? throw new UnauthorizedAccessException("Current user id claim is missing.");

    private async Task EnsureCanAccessOrderAsync(Guid customerId, CancellationToken ct)
    {
        if (_currentUser.Role != UserRole.Customer)
            return;

        var currentUserId = RequireCurrentUserId();
        var customer = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == customerId, ct);
        if (customer?.UserId != currentUserId)
            throw new UnauthorizedAccessException("Customer cannot access another customer's order.");
    }

    private static OrderDetailsDto ToDetailsDto(OrderFlow.Domain.Entities.Order order, string customerEmail) => new(
        order.Id,
        order.CustomerId,
        customerEmail,
        order.Status,
        order.TotalAmount.Amount,
        order.CreatedAtUtc,
        order.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice.Amount)).ToList(),
        order.History
            .OrderBy(h => h.ChangedAtUtc)
            .Select(h => new OrderStatusHistoryDto(h.OldStatus.ToString(), h.NewStatus.ToString(), h.ChangedAtUtc, h.ChangedByUserId))
            .ToList());
}

public record CreateOrderRequest(List<CreateOrderItemRequest> Items);
