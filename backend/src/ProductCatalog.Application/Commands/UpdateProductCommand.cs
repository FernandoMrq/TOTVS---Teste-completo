namespace ProductCatalog.Application.Commands;

public sealed record UpdateProductCommand(Guid Id, string Name, decimal Price, string? Description);
