using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Products;

public sealed class Product
{
    public Guid Id { get; private set; }

    public ProductName Name { get; private set; } = null!;

    public ProductPrice Price { get; private set; } = null!;

    public ProductDescription Description { get; private set; } = null!;

    private Product()
    {
    }

    public static Product Create(ProductName name, ProductPrice price, ProductDescription description)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Price = price,
            Description = description
        };
    }

    public void Rename(ProductName newName) => Name = newName;

    public void ChangePrice(ProductPrice newPrice) => Price = newPrice;

    public void UpdateDescription(ProductDescription description) => Description = description;
}
