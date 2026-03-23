namespace ProductCatalog.Application.Commands;

public sealed record CreateProductCommand(string Name, decimal Price, string? Description);
