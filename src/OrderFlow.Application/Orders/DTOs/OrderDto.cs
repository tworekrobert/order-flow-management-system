using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Orders.DTOs;

public record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<OrderItemDto> Items);

public record OrderDetailsDto(
    Guid Id,
    Guid CustomerId,
    string CustomerEmail,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    IReadOnlyCollection<OrderItemDto> Items,
    IReadOnlyCollection<OrderStatusHistoryDto> History);

public record OrderStatusHistoryDto(
    string OldStatus,
    string NewStatus,
    DateTime ChangedAtUtc,
    Guid? ChangedByUserId);

public record CreateOrderItemRequest(Guid ProductId, int Quantity);
