using ProductCatalog.Domain.Exceptions;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Tests;

public sealed class ProductPriceTests
{
    [Fact]
    public void Create_preserves_amount()
    {
        var price = ProductPrice.Create(42.5m);
        Assert.Equal(42.5m, price.Amount);
    }

    [Fact]
    public void Create_throws_when_negative()
    {
        Assert.Throws<DomainException>(() => ProductPrice.Create(-0.01m));
    }
}
