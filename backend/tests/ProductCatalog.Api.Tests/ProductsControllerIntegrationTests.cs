using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ProductCatalog.Api;

namespace ProductCatalog.Api.Tests;

public sealed class ProductsControllerIntegrationTests : IClassFixture<ProductCatalogWebApplicationFactory>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public ProductsControllerIntegrationTests(ProductCatalogWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Returns200AndProductsList()
    {
        var response = await _client.GetAsync("/api/products");
        response.EnsureSuccessStatusCode();

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(JsonOptions);
        Assert.NotNull(products);
    }

    [Fact]
    public async Task Create_Returns201AndProduct()
    {
        var create = new { name = "Widget", price = 19.99m, description = "A widget" };

        var response = await _client.PostAsJsonAsync("/api/products", create, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(product);
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Widget", product.Name);
        Assert.Equal(19.99m, product.Price);
        Assert.Equal("A widget", product.Description);
    }

    [Fact]
    public async Task GetById_Returns404_WhenNotFound()
    {
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ThenGetById_ReturnsProduct()
    {
        var create = new { name = "Item", price = 5.5m, description = "Desc" };
        var createResponse = await _client.PostAsJsonAsync("/api/products", create, JsonOptions);
        createResponse.EnsureSuccessStatusCode();

        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        getResponse.EnsureSuccessStatusCode();

        var product = await getResponse.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(product);
        Assert.Equal(created.Id, product.Id);
        Assert.Equal("Item", product.Name);
    }

    [Fact]
    public async Task Create_WithInvalidName_Returns400()
    {
        var create = new { name = "", price = 10m, description = (string?)null };

        var response = await _client.PostAsJsonAsync("/api/products", create, JsonOptions);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record ProductDto(Guid Id, string Name, decimal Price, string Description);
}
