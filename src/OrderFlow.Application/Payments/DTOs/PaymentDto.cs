using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Payments.DTOs;

public record PaymentDto(
    Guid Id,
    Guid OrderId,
    PaymentStatus Status,
    decimal Amount,
    string ProviderReference,
    DateTime CreatedAtUtc,
    DateTime? ConfirmedAtUtc);
