using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using System.Text.Json;

namespace OrderFlow.Application.Orders.Commands.StartProcessing;

public class StartProcessingCommandHandler : IRequestHandler<StartProcessingCommand>
{
    private readonly IApplicationDbContext _db;

    public StartProcessingCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(StartProcessingCommand request, CancellationToken cancellationToken)
    {
        var order = await _db.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        order.StartProcessing(request.ActingUserId);

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderProcessingStarted",
            JsonSerializer.Serialize(new { OrderId = order.Id })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "OrderProcessingStarted",
            nameof(Order),
            order.Id));

        await _db.SaveChangesAsync(cancellationToken);
    }
}
