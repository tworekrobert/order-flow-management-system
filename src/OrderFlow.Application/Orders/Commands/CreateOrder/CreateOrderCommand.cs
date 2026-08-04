using MediatR;
using OrderFlow.Application.Orders.DTOs;

namespace OrderFlow.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(Guid CustomerUserId, IReadOnlyCollection<CreateOrderItemRequest> Items) : IRequest<OrderDto>;
