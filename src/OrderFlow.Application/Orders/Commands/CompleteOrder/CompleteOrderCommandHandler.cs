using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using System.Text.Json;

namespace OrderFlow.Application.Orders.Commands.CompleteOrder;

public class CompleteOrderCommandHandler : IRequestHandler<CompleteOrderCommand>
{
    private readonly IApplicationDbContext _db;

    public CompleteOrderCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(CompleteOrderCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var order = await _db.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        order.Complete(request.ActingUserId);

        var shipment = await _db.Shipments
            .Where(s => s.OrderId == order.Id)
            .OrderByDescending(s => s.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"Shipment for order '{order.Id}' was not found.");
        shipment.MarkDelivered();

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderCompleted",
            JsonSerializer.Serialize(new { OrderId = order.Id })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "OrderCompleted",
            nameof(Order),
            order.Id,
            JsonSerializer.Serialize(new { ShipmentId = shipment.Id })));

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
