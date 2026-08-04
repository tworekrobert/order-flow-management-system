using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Payments.DTOs;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using System.Text.Json;

namespace OrderFlow.Application.Payments.Commands.FailPayment;

public class FailPaymentCommandHandler : IRequestHandler<FailPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _db;

    public FailPaymentCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<PaymentDto> Handle(FailPaymentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Payment '{request.PaymentId}' not found.");

        if (payment.Status == PaymentStatus.Failed)
            return ToDto(payment);

        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == payment.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{payment.OrderId}' not found.");

        if (order.Status != OrderStatus.PendingPayment)
            throw new BusinessRuleException($"Failed payment can only cancel an order in {OrderStatus.PendingPayment} status.");

        payment.Fail();
        order.Cancel(request.ActingUserId);

        foreach (var item in order.Items)
        {
            var stockItem = await _db.StockItems
                .FirstOrDefaultAsync(s => s.Id == item.StockItemId, cancellationToken)
                ?? throw new KeyNotFoundException($"Stock item '{item.StockItemId}' for order item '{item.Id}' was not found.");

            stockItem.Release(item.Quantity);
        }

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "PaymentFailed",
            JsonSerializer.Serialize(new { payment.OrderId, PaymentId = payment.Id, payment.ProviderReference })));
        _db.OutboxMessages.Add(OutboxMessage.Create(
            "OrderCancelled",
            JsonSerializer.Serialize(new { OrderId = order.Id, Reason = "PaymentFailed" })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "PaymentFailed",
            nameof(Payment),
            payment.Id,
            JsonSerializer.Serialize(new { payment.OrderId, payment.ProviderReference })));

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return ToDto(payment);
    }

    private static PaymentDto ToDto(Payment payment) => new(
        payment.Id,
        payment.OrderId,
        payment.Status,
        payment.Amount.Amount,
        payment.ProviderReference,
        payment.CreatedAtUtc,
        payment.ConfirmedAtUtc);
}
