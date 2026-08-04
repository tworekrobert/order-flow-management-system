using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using System.Text.Json;

namespace OrderFlow.Application.Orders.Commands.CancelOrder;

/// <summary>Cancelling an order releases every reserved StockItem back to Available.</summary>
public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IApplicationDbContext _db;

    public CancelOrderCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        order.Cancel(request.ActingUserId);

        foreach (var item in order.Items)
        {
            var stockItem = await _db.StockItems
                .FirstOrDefaultAsync(s => s.Id == item.StockItemId, cancellationToken)
                ?? throw new KeyNotFoundException($"Stock item '{item.StockItemId}' for order item '{item.Id}' was not found.");
            stockItem.Release(item.Quantity);
        }

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderCancelled",
            JsonSerializer.Serialize(new { OrderId = order.Id })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "OrderCancelled",
            nameof(Order),
            order.Id,
            JsonSerializer.Serialize(new { order.Status })));

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
