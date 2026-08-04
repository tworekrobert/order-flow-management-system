using FluentAssertions;
using OrderFlow.Domain.ValueObjects;
using Xunit;

namespace OrderFlow.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void NegativeAmount_Throws()
    {
        var act = () => new Money(-1m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Multiplication_ScalesAmount()
    {
        var money = new Money(9.99m) * 3;
        money.Amount.Should().Be(29.97m);
    }

    [Fact]
    public void Addition_SumsAmounts()
    {
        var total = new Money(10m) + new Money(5.50m);
        total.Amount.Should().Be(15.50m);
    }
}
