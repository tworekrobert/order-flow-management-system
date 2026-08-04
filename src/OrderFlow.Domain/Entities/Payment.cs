using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public class Payment : BaseAuditableEntity
{
    public Guid OrderId { get; private set; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public Money Amount { get; private set; }

    /// <summary>Simulated external operator reference; unique, used to keep confirmation idempotent.</summary>
    public string ProviderReference { get; private set; } = default!;
    public DateTime? ConfirmedAtUtc { get; private set; }

    private Payment() { }

    public static Payment Create(Guid orderId, Money amount, string providerReference)
    {
        if (string.IsNullOrWhiteSpace(providerReference))
            throw new ArgumentException("Provider reference is required.", nameof(providerReference));

        return new Payment
        {
            OrderId = orderId,
            Amount = amount,
            ProviderReference = providerReference.Trim(),
            Status = PaymentStatus.Pending
        };
    }

    public void Succeed()
    {
        // Idempotent on purpose: replaying the same webhook/confirmation must be a no-op,
        // not a second state change.
        if (Status == PaymentStatus.Succeeded) return;
        if (Status is PaymentStatus.Failed or PaymentStatus.Refunded)
            throw new BusinessRuleException($"Payment in status {Status} cannot be marked as succeeded.");

        Status = PaymentStatus.Succeeded;
        ConfirmedAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void Fail()
    {
        if (Status == PaymentStatus.Failed) return;
        if (Status is PaymentStatus.Succeeded or PaymentStatus.Refunded)
            throw new BusinessRuleException($"Payment in status {Status} cannot be marked as failed.");

        Status = PaymentStatus.Failed;
        Touch();
    }

    public void Refund()
    {
        if (Status == PaymentStatus.Refunded) return;
        if (Status != PaymentStatus.Succeeded)
            throw new BusinessRuleException("Only a succeeded payment can be refunded.");

        Status = PaymentStatus.Refunded;
        Touch();
    }
}
