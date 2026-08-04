namespace OrderFlow.Domain.Exceptions;

/// <summary>Raised when an operation is valid structurally but forbidden by the current business state.</summary>
public sealed class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message) : base(message) { }
}
