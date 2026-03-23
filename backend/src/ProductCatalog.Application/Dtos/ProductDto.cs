namespace ProductCatalog.Application.Dtos;

public sealed record ProductDto(Guid Id, string Name, decimal Price, string Description);
