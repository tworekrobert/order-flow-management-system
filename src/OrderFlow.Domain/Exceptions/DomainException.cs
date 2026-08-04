namespace OrderFlow.Domain.Exceptions;

/// <summary>Base type for every rule violation raised from inside the domain layer.</summary>
public abstract class DomainException : InvalidOperationException
{
    protected DomainException(string message) : base(message) { }
}
