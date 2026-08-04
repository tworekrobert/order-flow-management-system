using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Payments.DTOs;
using OrderFlow.Domain.Entities;
using System.Text.Json;

namespace OrderFlow.Application.Payments.Commands.RefundPayment;

public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _db;

    public RefundPaymentCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<PaymentDto> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Payment '{request.PaymentId}' not found.");

        if (payment.Status == Domain.Enums.PaymentStatus.Refunded)
            return ToDto(payment);

        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == payment.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{payment.OrderId}' not found.");

        payment.Refund();
        order.Refund(request.ActingUserId);

        foreach (var item in order.Items)
        {
            var stockItem = await _db.StockItems
                .FirstOrDefaultAsync(stock => stock.Id == item.StockItemId, cancellationToken)
                ?? throw new KeyNotFoundException($"Stock item '{item.StockItemId}' for order item '{item.Id}' was not found.");
            stockItem.Release(item.Quantity);
        }

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "PaymentRefunded",
            JsonSerializer.Serialize(new { OrderId = order.Id, PaymentId = payment.Id })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "PaymentRefunded",
            nameof(Payment),
            payment.Id,
            JsonSerializer.Serialize(new { OrderId = order.Id, payment.ProviderReference })));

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
