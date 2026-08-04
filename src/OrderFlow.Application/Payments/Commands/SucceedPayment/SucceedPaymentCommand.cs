using MediatR;
using OrderFlow.Application.Payments.DTOs;

namespace OrderFlow.Application.Payments.Commands.SucceedPayment;

public record SucceedPaymentCommand(Guid PaymentId, Guid? ActingUserId) : IRequest<PaymentDto>;
