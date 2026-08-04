namespace OrderFlow.Domain.Exceptions;

public sealed class PaymentAmountMismatchException : DomainException
{
    public PaymentAmountMismatchException(decimal expected, decimal actual)
        : base($"Payment amount {actual} does not match order total {expected}.") { }
}
