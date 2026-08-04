using OrderFlow.Domain.Common;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid StockItemId { get; private set; }
    public int Quantity { get; private set; }

    /// <summary>
    /// Copied from Product.Price at the moment the order is created, so a later
    /// price change never retroactively changes the total of a past order.
    /// </summary>
    public Money UnitPrice { get; private set; }

    private OrderItem() { }

    internal static OrderItem Create(Guid productId, Guid stockItemId, int quantity, Money unitPrice)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (stockItemId == Guid.Empty) throw new ArgumentException("Stock item id is required.", nameof(stockItemId));

        return new OrderItem
        {
            ProductId = productId,
            StockItemId = stockItemId,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }

    public Money LineTotal => UnitPrice * Quantity;

    internal void AttachToOrder(Guid orderId) => OrderId = orderId;
}
