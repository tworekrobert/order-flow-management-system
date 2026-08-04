using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Payments.DTOs;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using System.Text.Json;

namespace OrderFlow.Application.Payments.Commands.SucceedPayment;

public class SucceedPaymentCommandHandler : IRequestHandler<SucceedPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _db;

    public SucceedPaymentCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<PaymentDto> Handle(SucceedPaymentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.BeginTransactionAsync(cancellationToken);

        var payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Payment '{request.PaymentId}' not found.");

        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == payment.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{payment.OrderId}' not found.");

        if (payment.Status == PaymentStatus.Succeeded)
            return ToDto(payment);

        payment.Succeed();
        order.MarkPaid(payment.Amount, request.ActingUserId);

        _db.OutboxMessages.Add(OutboxMessage.Create(
            "PaymentSucceeded",
            JsonSerializer.Serialize(new { OrderId = order.Id, PaymentId = payment.Id, payment.ProviderReference })));
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "PaymentSucceeded",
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
