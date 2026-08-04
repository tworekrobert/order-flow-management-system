using MediatR;

namespace OrderFlow.Application.Orders.Commands.CompleteOrder;

public record CompleteOrderCommand(Guid OrderId, Guid? ActingUserId) : IRequest;
