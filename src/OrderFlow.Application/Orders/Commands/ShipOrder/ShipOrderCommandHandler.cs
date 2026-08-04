using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Shipments.DTOs;
using OrderFlow.Domain.Entities;
using System.Text.Json;

namespace OrderFlow.Application.Orders.Commands.ShipOrder;

/// <summary>Blocks shipping an unpaid order — Order.MarkShipped() enforces Processing -> Shipped only.</summary>
public class ShipOrderCommandHandler : IRequestHandler<ShipOrderCommand, ShipmentDto>
{
    private readonly IApplicationDbContext _db;

    public ShipOrderCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<ShipmentDto> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        var trackingNumber = $"OF-{DateTime.UtcNow:yyyyMMdd}-{order.Id.ToString()[..8].ToUpperInvariant()}";
        var shipment = Shipment.Create(order.Id, trackingNumber);
        shipment.MarkShipped();

        order.MarkShipped(request.ActingUserId);

        foreach (var item in order.Items)
        {
            var stockItem = await _db.StockItems
                .FirstOrDefaultAsync(s => s.Id == item.StockItemId, cancellationToken)
                ?? throw new KeyNotFoundException($"Stock item '{item.StockItemId}' for order item '{item.Id}' was not found.");
            stockItem.Fulfill(item.Quantity);
        }

        _db.Shipments.Add(shipment);
        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderShipped",
            JsonSerializer.Serialize(new { OrderId = order.Id, trackingNumber })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "OrderShipped",
            nameof(Order),
            order.Id,
            JsonSerializer.Serialize(new { shipment.Id, shipment.TrackingNumber })));

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ShipmentDto(
            shipment.Id,
            shipment.OrderId,
            shipment.Status,
            shipment.TrackingNumber,
            shipment.ShippedAtUtc,
            shipment.CreatedAtUtc);
    }
}
