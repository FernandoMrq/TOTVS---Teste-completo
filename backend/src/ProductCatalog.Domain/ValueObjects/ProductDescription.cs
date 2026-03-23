using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Domain.ValueObjects;

public sealed class ProductDescription
{
    public const int MaxLength = 2000;

    public string Value { get; private set; } = string.Empty;

    private ProductDescription()
    {
    }

    public static ProductDescription Create(string? value)
    {
        var text = value?.Trim() ?? string.Empty;
        if (text.Length > MaxLength)
        {
            throw new DomainException($"Description cannot exceed {MaxLength} characters.");
        }

        return new ProductDescription { Value = text };
    }
}
