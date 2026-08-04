using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Shipments.DTOs;

public record ShipmentDto(
    Guid Id,
    Guid OrderId,
    ShipmentStatus Status,
    string TrackingNumber,
    DateTime? ShippedAtUtc,
    DateTime CreatedAtUtc);
