using ProductCatalog.Application.Abstractions;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Dtos;
using ProductCatalog.Application.Exceptions;
using ProductCatalog.Domain.Products;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Application.Services;

public sealed class ProductApplicationService(IProductRepository repository) : IProductApplicationService
{
    public async Task<ProductDto> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var name = ProductName.Create(command.Name);
        var price = ProductPrice.Create(command.Price);
        var description = ProductDescription.Create(command.Description);
        var product = Product.Create(name, price, description);
        await repository.AddAsync(product, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);
        return MapToDto(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product with id '{id}' was not found.");
        }

        await repository.DeleteAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product with id '{id}' was not found.");
        }

        return MapToDto(product);
    }

    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var products = await repository.ListAsync(cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductDto> UpdateAsync(UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException($"Product with id '{command.Id}' was not found.");
        }

        product.Rename(ProductName.Create(command.Name));
        product.ChangePrice(ProductPrice.Create(command.Price));
        product.UpdateDescription(ProductDescription.Create(command.Description));

        await repository.UpdateAsync(product, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return MapToDto(product);
    }

    private static ProductDto MapToDto(Product product) =>
        new(product.Id, product.Name.Value, product.Price.Amount, product.Description.Value);
}
