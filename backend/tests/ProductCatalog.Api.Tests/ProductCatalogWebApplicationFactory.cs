using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using ProductCatalog.Api;

namespace ProductCatalog.Api.Tests;

public sealed class ProductCatalogWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _testDbName = $"test_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration(config =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ProductCatalog"] = _testDbName,
            });
        });
    }
}
