using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Application.Abstractions;
using ProductCatalog.Infrastructure.Persistence;
using ProductCatalog.Infrastructure.Persistence.Repositories;

namespace ProductCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string? connectionString = null,
        IConfiguration? configuration = null)
    {
        var databaseName = connectionString
            ?? configuration?["ConnectionStrings:ProductCatalog"]
            ?? "ProductCatalog";

        services.AddDbContext<ProductCatalogDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}
