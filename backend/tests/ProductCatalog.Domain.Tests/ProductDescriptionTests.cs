using ProductCatalog.Domain.Exceptions;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Tests;

public sealed class ProductDescriptionTests
{
    [Fact]
    public void Create_allows_empty()
    {
        var d = ProductDescription.Create(null);
        Assert.Equal(string.Empty, d.Value);
    }

    [Fact]
    public void Create_throws_when_too_long()
    {
        var longText = new string('a', ProductDescription.MaxLength + 1);
        Assert.Throws<DomainException>(() => ProductDescription.Create(longText));
    }
}
