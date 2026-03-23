using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Domain.ValueObjects;

public sealed class ProductName
{
    public const int MaxLength = 200;

    public string Value { get; private set; } = string.Empty;

    private ProductName()
    {
    }

    public static ProductName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Product name is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"Product name cannot exceed {MaxLength} characters.");
        }

        return new ProductName { Value = trimmed };
    }
}
