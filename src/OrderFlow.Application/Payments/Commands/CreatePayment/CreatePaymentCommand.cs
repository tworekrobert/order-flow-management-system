using MediatR;
using OrderFlow.Application.Payments.DTOs;

namespace OrderFlow.Application.Payments.Commands.CreatePayment;

public record CreatePaymentCommand(Guid OrderId, string? ProviderReference, Guid? ActingUserId) : IRequest<PaymentDto>;
