using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Shipments.DTOs;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/shipments")]
[Authorize]
public class ShipmentsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ShipmentsController(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ShipmentDto>> GetById(Guid id, CancellationToken ct)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new KeyNotFoundException($"Shipment '{id}' not found.");

        await EnsureCanAccessOrderAsync(shipment.OrderId, ct);

        return Ok(new ShipmentDto(
            shipment.Id,
            shipment.OrderId,
            shipment.Status,
            shipment.TrackingNumber,
            shipment.ShippedAtUtc,
            shipment.CreatedAtUtc));
    }

    private async Task EnsureCanAccessOrderAsync(Guid orderId, CancellationToken ct)
    {
        if (_currentUser.Role != UserRole.Customer)
            return;

        var currentUserId = _currentUser.UserId ?? throw new UnauthorizedAccessException("Current user id claim is missing.");
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct)
            ?? throw new KeyNotFoundException($"Order '{orderId}' not found.");
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == order.CustomerId, ct);

        if (customer?.UserId != currentUserId)
            throw new UnauthorizedAccessException("Customer cannot access another customer's shipment.");
    }
}
