using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

/// <summary>
/// Aggregate root for the whole order lifecycle. Every status change goes through
/// <see cref="TransitionTo"/> so the allowed-transitions table below is the single
/// source of truth — controllers and handlers never set Status directly.
///
/// Draft -> PendingPayment -> Paid -> Processing -> Shipped -> Completed
///                |                        |
///                v                        v
///            Cancelled                Cancelled
///                          Paid -> Refunded
/// </summary>
public class Order : BaseAuditableEntity
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Draft] = new[] { OrderStatus.PendingPayment },
        [OrderStatus.PendingPayment] = new[] { OrderStatus.Paid, OrderStatus.Cancelled },
        [OrderStatus.Paid] = new[] { OrderStatus.Processing, OrderStatus.Refunded },
        [OrderStatus.Processing] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
        [OrderStatus.Shipped] = new[] { OrderStatus.Completed },
        [OrderStatus.Completed] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>(),
        [OrderStatus.Refunded] = Array.Empty<OrderStatus>(),
    };

    private readonly List<OrderItem> _items = new();
    private readonly List<OrderStatusHistory> _history = new();

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IReadOnlyCollection<OrderStatusHistory> History => _history.AsReadOnly();

    public Money TotalAmount => _items.Aggregate(Money.Zero, (sum, i) => sum + i.LineTotal);

    private Order() { }

    /// <summary>
    /// Creates a Draft order. Stock reservation happens separately (in the same DB
    /// transaction, via StockItem.Reserve) — see CreateOrderCommandHandler.
    /// </summary>
    public static Order CreateDraft(Guid customerId, IEnumerable<(Guid ProductId, Guid StockItemId, int Quantity, Money UnitPrice)> lines)
    {
        var order = new Order { CustomerId = customerId };

        foreach (var line in lines)
        {
            var item = OrderItem.Create(line.ProductId, line.StockItemId, line.Quantity, line.UnitPrice);
            item.AttachToOrder(order.Id);
            order._items.Add(item);
        }

        if (order._items.Count == 0)
            throw new EmptyOrderException();

        return order;
    }

    public void MarkAwaitingPayment(Guid? actingUserId = null) => TransitionTo(OrderStatus.PendingPayment, actingUserId);

    public void MarkPaid(Money amountPaid, Guid? actingUserId = null)
    {
        if (amountPaid.Amount != TotalAmount.Amount)
            throw new PaymentAmountMismatchException(TotalAmount.Amount, amountPaid.Amount);

        TransitionTo(OrderStatus.Paid, actingUserId);
    }

    public void StartProcessing(Guid? actingUserId = null) => TransitionTo(OrderStatus.Processing, actingUserId);

    public void MarkShipped(Guid? actingUserId = null) => TransitionTo(OrderStatus.Shipped, actingUserId);

    public void Complete(Guid? actingUserId = null) => TransitionTo(OrderStatus.Completed, actingUserId);

    /// <summary>Only allowed before shipment — the caller is responsible for releasing the stock reservation.</summary>
    public void Cancel(Guid? actingUserId = null) => TransitionTo(OrderStatus.Cancelled, actingUserId);

    public void Refund(Guid? actingUserId = null) => TransitionTo(OrderStatus.Refunded, actingUserId);

    private void TransitionTo(OrderStatus target, Guid? actingUserId)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(target))
            throw new InvalidOrderStatusTransitionException(Status, target);

        var previous = Status;
        Status = target;
        _history.Add(OrderStatusHistory.Record(Id, previous, target, actingUserId));
        Touch();
    }
}
