using MediatR;
using OrderFlow.Application.Payments.DTOs;

namespace OrderFlow.Application.Payments.Commands.RefundPayment;

public record RefundPaymentCommand(Guid PaymentId, Guid? ActingUserId) : IRequest<PaymentDto>;
