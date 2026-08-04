namespace OrderFlow.Domain.Exceptions;

public sealed class InsufficientStockException : DomainException
{
    public Guid ProductId { get; }

    public InsufficientStockException(Guid productId, int requested, int available)
        : base($"Product '{productId}' has insufficient stock. Requested {requested}, available {available}.")
    {
        ProductId = productId;
    }
}
