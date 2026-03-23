namespace ProductCatalog.Api.Contracts;

public sealed class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Description { get; set; }
}
