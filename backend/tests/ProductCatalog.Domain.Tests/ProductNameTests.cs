using ProductCatalog.Domain.Exceptions;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Tests;

public sealed class ProductNameTests
{
    [Fact]
    public void Create_trims_and_preserves_value()
    {
        var name = ProductName.Create("  Sample  ");
        Assert.Equal("Sample", name.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_throws_when_empty(string value)
    {
        Assert.Throws<DomainException>(() => ProductName.Create(value));
    }

    [Fact]
    public void Create_throws_when_too_long()
    {
        var longName = new string('a', ProductName.MaxLength + 1);
        Assert.Throws<DomainException>(() => ProductName.Create(longName));
    }
}
