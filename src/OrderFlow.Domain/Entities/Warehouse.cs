using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public class Warehouse : BaseAuditableEntity
{
    public string Name { get; private set; } = default!;
    public string Address { get; private set; } = default!;

    private Warehouse() { }

    public static Warehouse Create(string name, string address) => new()
    {
        Name = Validate(name, nameof(name)),
        Address = Validate(address, nameof(address))
    };

    public void Update(string name, string address)
    {
        Name = Validate(name, nameof(name));
        Address = Validate(address, nameof(address));
        Touch();
    }

    private static string Validate(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{paramName} is required.", paramName);

        return value.Trim();
    }
}
