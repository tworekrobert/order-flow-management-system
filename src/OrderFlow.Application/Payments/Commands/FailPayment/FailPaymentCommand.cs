using MediatR;
using OrderFlow.Application.Payments.DTOs;

namespace OrderFlow.Application.Payments.Commands.FailPayment;

public record FailPaymentCommand(Guid PaymentId, Guid? ActingUserId) : IRequest<PaymentDto>;
