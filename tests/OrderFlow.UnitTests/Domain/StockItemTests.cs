using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Exceptions;
using Xunit;

namespace OrderFlow.UnitTests.Domain;

public class StockItemTests
{
    [Fact]
    public void Reserve_ReducesAvailable_IncreasesReserved()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 5);

        stock.Reserve(2);

        stock.AvailableQuantity.Should().Be(3);
        stock.ReservedQuantity.Should().Be(2);
    }

    [Fact]
    public void Reserve_MoreThanAvailable_ThrowsInsufficientStock()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 1);

        var act = () => stock.Reserve(2);

        act.Should().Throw<InsufficientStockException>();
    }

    [Fact]
    public void Release_ReturnsQuantityToAvailable()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 5);
        stock.Reserve(3);

        stock.Release(3);

        stock.AvailableQuantity.Should().Be(5);
        stock.ReservedQuantity.Should().Be(0);
    }

    [Fact]
    public void Release_MoreThanReserved_Throws()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 5);
        stock.Reserve(2);

        var act = () => stock.Release(3);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Fulfill_ClearsReservedWithoutTouchingAvailable()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 5);
        stock.Reserve(3);

        stock.Fulfill(3);

        stock.ReservedQuantity.Should().Be(0);
        stock.AvailableQuantity.Should().Be(2);
    }

    [Fact]
    public void Fulfill_MoreThanReserved_Throws()
    {
        var stock = StockItem.Create(Guid.NewGuid(), Guid.NewGuid(), initialQuantity: 5);
        stock.Reserve(2);

        var act = () => stock.Fulfill(3);

        act.Should().Throw<InvalidOperationException>();
    }
}
