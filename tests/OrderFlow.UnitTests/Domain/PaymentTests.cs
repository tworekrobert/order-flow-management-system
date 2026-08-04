using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.ValueObjects;
using Xunit;

namespace OrderFlow.UnitTests.Domain;

public class PaymentTests
{
    [Fact]
    public void Succeed_Is_Idempotent_For_Already_Succeeded_Payment()
    {
        var payment = Payment.Create(Guid.NewGuid(), new Money(25m), "provider-1");

        payment.Succeed();
        var confirmedAt = payment.ConfirmedAtUtc;
        payment.Succeed();

        payment.Status.Should().Be(PaymentStatus.Succeeded);
        payment.ConfirmedAtUtc.Should().Be(confirmedAt);
    }

    [Fact]
    public void Failed_Payment_Cannot_Be_Marked_As_Succeeded()
    {
        var payment = Payment.Create(Guid.NewGuid(), new Money(25m), "provider-2");
        payment.Fail();

        var act = () => payment.Succeed();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Only_Succeeded_Payment_Can_Be_Refunded()
    {
        var pending = Payment.Create(Guid.NewGuid(), new Money(25m), "provider-3");

        var act = () => pending.Refund();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Refund_Is_Idempotent_For_Already_Refunded_Payment()
    {
        var payment = Payment.Create(Guid.NewGuid(), new Money(25m), "provider-4");
        payment.Succeed();

        payment.Refund();
        payment.Refund();

        payment.Status.Should().Be(PaymentStatus.Refunded);
    }
}
