using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Domain.ValueObjects;

public sealed class ProductPrice
{
    public decimal Amount { get; private set; }

    private ProductPrice()
    {
    }

    public static ProductPrice Create(decimal amount)
    {
        if (amount < 0)
        {
            throw new DomainException("Price cannot be negative.");
        }

        return new ProductPrice { Amount = amount };
    }
}
