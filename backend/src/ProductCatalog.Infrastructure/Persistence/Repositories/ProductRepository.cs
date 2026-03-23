using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Abstractions;
using ProductCatalog.Domain.Products;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(ProductCatalogDbContext context) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        await context.Products.AddAsync(product, cancellationToken);

    public Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        context.Products.Remove(product);
        return Task.CompletedTask;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default)
    {
        var products = await context.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Complex-type properties are not translated to ORDER BY; sort in memory (fine for in-memory DB).
        return products.OrderBy(p => p.Name.Value).ToList();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        context.Products.Update(product);
        return Task.CompletedTask;
    }
}
