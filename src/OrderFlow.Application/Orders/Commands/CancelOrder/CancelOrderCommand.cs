using MediatR;

namespace OrderFlow.Application.Orders.Commands.CancelOrder;

public record CancelOrderCommand(Guid OrderId, Guid? ActingUserId) : IRequest;
