using OrderFlow.Domain.Common;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public string Sku { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public string Category { get; private set; } = default!;
    public Money Price { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Product() { }

    public static Product Create(string sku, string name, string? description, string category, Money price) => new()
    {
        Sku = NormalizeSku(sku),
        Name = ValidateName(name),
        Description = NormalizeDescription(description),
        Category = ValidateCategory(category),
        Price = price,
        IsActive = true
    };

    public void UpdateDetails(string name, string? description, string category, Money price)
    {
        Name = ValidateName(name);
        Description = NormalizeDescription(description);
        Category = ValidateCategory(category);
        Price = price;
        Touch();
    }

    /// <summary>
    /// Products are never hard-deleted once referenced by an order — only deactivated,
    /// so historical OrderItems keep a valid reference and their own frozen unit price.
    /// </summary>
    public void Deactivate()
    {
        if (!IsActive) return;

        IsActive = false;
        Touch();
    }

    private static string NormalizeSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.", nameof(sku));

        return sku.Trim().ToUpperInvariant();
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        return name.Trim();
    }

    private static string ValidateCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Product category is required.", nameof(category));

        return category.Trim();
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
