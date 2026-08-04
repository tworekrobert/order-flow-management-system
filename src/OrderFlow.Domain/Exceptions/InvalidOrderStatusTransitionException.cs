using OrderFlow.Domain.Enums;

namespace OrderFlow.Domain.Exceptions;

public sealed class InvalidOrderStatusTransitionException : DomainException
{
    public OrderStatus From { get; }
    public OrderStatus To { get; }

    public InvalidOrderStatusTransitionException(OrderStatus from, OrderStatus to)
        : base($"Cannot transition order from '{from}' to '{to}'.")
    {
        From = from;
        To = to;
    }
}
