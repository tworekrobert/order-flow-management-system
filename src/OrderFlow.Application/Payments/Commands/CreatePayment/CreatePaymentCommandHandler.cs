using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Payments.DTOs;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using System.Text.Json;

namespace OrderFlow.Application.Payments.Commands.CreatePayment;

public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _db;

    public CreatePaymentCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{request.OrderId}' not found.");

        if (order.Status != OrderStatus.PendingPayment)
            throw new BusinessRuleException($"Payment can only be created for an order in {OrderStatus.PendingPayment} status.");

        var providerReference = string.IsNullOrWhiteSpace(request.ProviderReference)
            ? $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{order.Id.ToString()[..8].ToUpperInvariant()}"
            : request.ProviderReference.Trim();

        var existing = await _db.Payments
            .FirstOrDefaultAsync(p => p.ProviderReference == providerReference, cancellationToken);
        if (existing is not null)
        {
            if (existing.OrderId != order.Id)
                throw new BusinessRuleException("Provider reference is already used by another order.");

            return ToDto(existing);
        }

        var payment = Payment.Create(order.Id, order.TotalAmount, providerReference);
        _db.Payments.Add(payment);
        _db.AuditLogs.Add(AuditLog.Record(
            request.ActingUserId,
            "PaymentCreated",
            nameof(Payment),
            payment.Id,
            JsonSerializer.Serialize(new { payment.OrderId, Amount = payment.Amount.Amount, payment.ProviderReference })));
        await _db.SaveChangesAsync(cancellationToken);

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
