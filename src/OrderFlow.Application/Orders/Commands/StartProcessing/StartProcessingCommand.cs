using MediatR;

namespace OrderFlow.Application.Orders.Commands.StartProcessing;

public record StartProcessingCommand(Guid OrderId, Guid? ActingUserId) : IRequest;
