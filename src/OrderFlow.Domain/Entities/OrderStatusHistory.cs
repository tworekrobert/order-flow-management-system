using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Domain.Entities;

public class OrderStatusHistory : BaseEntity
{
    public Guid OrderId { get; private set; }
    public OrderStatus OldStatus { get; private set; }
    public OrderStatus NewStatus { get; private set; }
    public DateTime ChangedAtUtc { get; private set; }
    public Guid? ChangedByUserId { get; private set; }

    private OrderStatusHistory() { }

    internal static OrderStatusHistory Record(Guid orderId, OrderStatus oldStatus, OrderStatus newStatus, Guid? changedBy) => new()
    {
        OrderId = orderId,
        OldStatus = oldStatus,
        NewStatus = newStatus,
        ChangedAtUtc = DateTime.UtcNow,
        ChangedByUserId = changedBy
    };
}
