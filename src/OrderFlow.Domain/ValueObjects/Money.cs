namespace OrderFlow.Domain.ValueObjects;

/// <summary>
/// Immutable value object wrapping a monetary amount.
/// Guarantees a non-negative amount everywhere it is used in the domain,
/// removing the need to sprinkle "amount < 0" checks across entities.
/// </summary>
public readonly record struct Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Money amount cannot be negative.");

        Amount = amount;
    }

    public static Money Zero => new(0m);

    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
    public static Money operator *(Money a, int quantity) => new(a.Amount * quantity);

    public override string ToString() => Amount.ToString("0.00");
}
