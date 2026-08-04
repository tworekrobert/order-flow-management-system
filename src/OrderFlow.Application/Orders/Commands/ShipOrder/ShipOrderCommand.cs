using MediatR;
using OrderFlow.Application.Shipments.DTOs;

namespace OrderFlow.Application.Orders.Commands.ShipOrder;

public record ShipOrderCommand(Guid OrderId, Guid? ActingUserId) : IRequest<ShipmentDto>;
