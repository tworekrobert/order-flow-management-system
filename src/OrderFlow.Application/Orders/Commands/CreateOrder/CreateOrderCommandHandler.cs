using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Orders.DTOs;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;
using System.Text.Json;

namespace OrderFlow.Application.Orders.Commands.CreateOrder;

/// <summary>
/// Reserving stock and creating the order happen inside a single database transaction.
/// If two requests race
/// for the last unit, EF Core's optimistic concurrency check on StockItem's mapped
/// Postgres <c>xmin</c> token makes
/// the loser throw DbUpdateConcurrencyException, which the API layer maps to 409 Conflict
/// (see Api/Middleware/ExceptionHandlingMiddleware). The reservation never oversells.
/// </summary>
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IApplicationDbContext _db;

    public CreateOrderCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.UserId == request.CustomerUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"Customer profile for user '{request.CustomerUserId}' was not found.");

        var lines = new List<(Guid ProductId, Guid StockItemId, int Quantity, Money UnitPrice)>();

        foreach (var requested in request.Items)
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Id == requested.ProductId && p.IsActive, cancellationToken)
                ?? throw new KeyNotFoundException($"Product '{requested.ProductId}' not found or inactive.");

            // Prefer the warehouse with the largest available quantity. A production
            // routing strategy can replace this policy without changing the aggregate.
            var stockItem = await _db.StockItems
                .Where(s => s.ProductId == requested.ProductId && s.AvailableQuantity >= requested.Quantity)
                .OrderByDescending(s => s.AvailableQuantity)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InsufficientStockException(requested.ProductId, requested.Quantity, 0);

            // Reserve() throws InsufficientStockException if another transaction beat us to it
            // between the query above and here; SaveChanges() below still re-checks via xmin.
            stockItem.Reserve(requested.Quantity);

            lines.Add((requested.ProductId, stockItem.Id, requested.Quantity, product.Price));
        }

        var order = Order.CreateDraft(customer.Id, lines);
        order.MarkAwaitingPayment(request.CustomerUserId);

        _db.Orders.Add(order);

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderCreated",
            JsonSerializer.Serialize(new { OrderId = order.Id, CustomerId = customer.Id })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.CustomerUserId,
            "OrderCreated",
            nameof(Order),
            order.Id,
            JsonSerializer.Serialize(new { CustomerId = customer.Id, Total = order.TotalAmount.Amount })));

        // Throws DbUpdateConcurrencyException -> 409 Conflict if a StockItem xmin token
        // changed since it was read above (i.e. someone else reserved concurrently).
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new OrderDto(
            order.Id,
            order.CustomerId,
            order.Status,
            order.TotalAmount.Amount,
            order.CreatedAtUtc,
            order.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice.Amount)).ToList());
    }
}
