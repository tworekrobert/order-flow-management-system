using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Domain.Entities;

public class Shipment : BaseAuditableEntity
{
    public Guid OrderId { get; private set; }
    public ShipmentStatus Status { get; private set; } = ShipmentStatus.Preparing;
    public string TrackingNumber { get; private set; } = default!;
    public DateTime? ShippedAtUtc { get; private set; }

    private Shipment() { }

    public static Shipment Create(Guid orderId, string trackingNumber)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order id is required.", nameof(orderId));
        if (string.IsNullOrWhiteSpace(trackingNumber))
            throw new ArgumentException("Tracking number is required.", nameof(trackingNumber));

        return new Shipment
        {
            OrderId = orderId,
            TrackingNumber = trackingNumber.Trim(),
            Status = ShipmentStatus.Preparing
        };
    }

    public void MarkShipped()
    {
        if (Status == ShipmentStatus.Shipped) return;
        if (Status != ShipmentStatus.Preparing)
            throw new BusinessRuleException($"Shipment in status {Status} cannot be marked as shipped.");

        Status = ShipmentStatus.Shipped;
        ShippedAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void MarkDelivered()
    {
        if (Status == ShipmentStatus.Delivered) return;
        if (Status != ShipmentStatus.Shipped)
            throw new BusinessRuleException($"Shipment in status {Status} cannot be marked as delivered.");

        Status = ShipmentStatus.Delivered;
        Touch();
    }
}
