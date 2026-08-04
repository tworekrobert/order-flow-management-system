using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public class Customer : BaseAuditableEntity
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? Phone { get; private set; }

    private Customer() { }

    public static Customer Create(Guid userId, string firstName, string lastName, string? phone) => new()
    {
        UserId = userId,
        FirstName = Validate(firstName, nameof(firstName)),
        LastName = Validate(lastName, nameof(lastName)),
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()
    };

    private static string Validate(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{paramName} is required.", paramName);

        return value.Trim();
    }
}
