using OrderFlow.Domain.Common;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Domain.Entities;

/// <summary>
/// Tracks physical vs. reserved stock for one product in one warehouse.
/// A shadow Postgres <c>xmin</c> column is mapped as the optimistic-concurrency token
/// in Infrastructure/Persistence/Configurations/StockItemConfiguration.
/// EF Core throws DbUpdateConcurrencyException when two requests try to reserve
/// the same row at once — that's what turns "last unit sold twice" into a 409, not a bug.
/// </summary>
public class StockItem : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int LowStockThreshold { get; private set; }

    private StockItem() { }

    public static StockItem Create(Guid productId, Guid warehouseId, int initialQuantity, int lowStockThreshold = 5)
    {
        if (initialQuantity < 0) throw new ArgumentOutOfRangeException(nameof(initialQuantity));
        if (lowStockThreshold < 0) throw new ArgumentOutOfRangeException(nameof(lowStockThreshold));

        return new StockItem
        {
            ProductId = productId,
            WarehouseId = warehouseId,
            AvailableQuantity = initialQuantity,
            ReservedQuantity = 0,
            LowStockThreshold = lowStockThreshold
        };
    }

    public bool IsLowStock => AvailableQuantity <= LowStockThreshold;

    public void AdjustAvailableQuantity(int delta)
    {
        var newQuantity = AvailableQuantity + delta;
        if (newQuantity < 0)
            throw new BusinessRuleException("Stock adjustment cannot make available quantity negative.");

        AvailableQuantity = newQuantity;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        AvailableQuantity += quantity;
    }

    /// <summary>Moves quantity from Available to Reserved. Called inside the CreateOrder transaction.</summary>
    public void Reserve(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

        if (AvailableQuantity < quantity)
            throw new InsufficientStockException(ProductId, quantity, AvailableQuantity);

        AvailableQuantity -= quantity;
        ReservedQuantity += quantity;
    }

    /// <summary>Order cancelled before shipment — the reservation goes back to Available.</summary>
    public void Release(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (ReservedQuantity < quantity)
            throw new BusinessRuleException("Cannot release more stock than currently reserved.");

        ReservedQuantity -= quantity;
        AvailableQuantity += quantity;
    }

    /// <summary>Order shipped — reserved stock leaves the warehouse for good.</summary>
    public void Fulfill(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (ReservedQuantity < quantity)
            throw new BusinessRuleException("Cannot fulfil more stock than currently reserved.");

        ReservedQuantity -= quantity;
    }
}
