using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;
using Xunit;

namespace OrderFlow.UnitTests.Domain;

public class OrderTests
{
    private static Order CreateSampleOrder(int quantity = 2, decimal unitPrice = 10m) =>
        Order.CreateDraft(Guid.NewGuid(), new[]
        {
            (ProductId: Guid.NewGuid(), StockItemId: Guid.NewGuid(), Quantity: quantity, UnitPrice: new Money(unitPrice))
        });

    [Fact]
    public void CreateDraft_WithNoItems_ThrowsEmptyOrderException()
    {
        var act = () => Order.CreateDraft(Guid.NewGuid(), Array.Empty<(Guid, Guid, int, Money)>());

        act.Should().Throw<EmptyOrderException>();
    }

    [Fact]
    public void TotalAmount_IsSumOfLineTotals()
    {
        var order = CreateSampleOrder(quantity: 3, unitPrice: 15m);

        order.TotalAmount.Amount.Should().Be(45m);
    }

    [Fact]
    public void MarkPaid_OnlyAllowedFromPendingPayment()
    {
        var order = CreateSampleOrder(quantity: 1, unitPrice: 10m);

        // Still Draft -> MarkPaid is not a legal transition yet.
        var act = () => order.MarkPaid(new Money(10m));

        act.Should().Throw<InvalidOrderStatusTransitionException>();
    }

    [Fact]
    public void MarkPaid_WithMismatchedAmount_Throws()
    {
        var order = CreateSampleOrder(quantity: 1, unitPrice: 10m);
        order.MarkAwaitingPayment();

        var act = () => order.MarkPaid(new Money(9.99m));

        act.Should().Throw<PaymentAmountMismatchException>();
    }

    [Fact]
    public void FullHappyPath_TransitionsThroughEveryStatus()
    {
        var order = CreateSampleOrder(quantity: 1, unitPrice: 10m);

        order.MarkAwaitingPayment();
        order.MarkPaid(new Money(10m));
        order.StartProcessing();
        order.MarkShipped();
        order.Complete();

        order.Status.Should().Be(OrderStatus.Completed);
        order.History.Should().HaveCount(5);
    }

    [Fact]
    public void Cannot_Ship_An_Unpaid_Order()
    {
        var order = CreateSampleOrder();
        order.MarkAwaitingPayment();

        // Skips Paid/Processing entirely.
        var act = () => order.MarkShipped();

        act.Should().Throw<InvalidOrderStatusTransitionException>();
    }

    [Fact]
    public void Refund_OnlyAllowedFromPaid()
    {
        var order = CreateSampleOrder();
        order.MarkAwaitingPayment();
        order.MarkPaid(new Money(order.TotalAmount.Amount));

        order.Refund();

        order.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public void Cancel_NotAllowed_AfterShipped()
    {
        var order = CreateSampleOrder();
        order.MarkAwaitingPayment();
        order.MarkPaid(new Money(order.TotalAmount.Amount));
        order.StartProcessing();
        order.MarkShipped();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOrderStatusTransitionException>();
    }
}
