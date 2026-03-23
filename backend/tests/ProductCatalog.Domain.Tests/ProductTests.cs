using ProductCatalog.Domain.Products;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Tests;

public sealed class ProductTests
{
    [Fact]
    public void Create_sets_description()
    {
        var product = Product.Create(
            ProductName.Create("Item"),
            ProductPrice.Create(5m),
            ProductDescription.Create("A sample"));
        Assert.Equal("A sample", product.Description.Value);
    }

    [Fact]
    public void Rename_updates_name()
    {
        var product = Product.Create(
            ProductName.Create("Old"),
            ProductPrice.Create(1m),
            ProductDescription.Create(string.Empty));
        product.Rename(ProductName.Create("New"));
        Assert.Equal("New", product.Name.Value);
    }

    [Fact]
    public void ChangePrice_updates_price()
    {
        var product = Product.Create(
            ProductName.Create("Item"),
            ProductPrice.Create(1m),
            ProductDescription.Create(string.Empty));
        product.ChangePrice(ProductPrice.Create(99.9m));
        Assert.Equal(99.9m, product.Price.Amount);
    }

    [Fact]
    public void UpdateDescription_updates_text()
    {
        var product = Product.Create(
            ProductName.Create("Item"),
            ProductPrice.Create(1m),
            ProductDescription.Create("A"));
        product.UpdateDescription(ProductDescription.Create("B"));
        Assert.Equal("B", product.Description.Value);
    }
}
