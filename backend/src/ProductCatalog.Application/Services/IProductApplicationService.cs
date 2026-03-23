using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Dtos;

namespace ProductCatalog.Application.Services;

public interface IProductApplicationService
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateAsync(UpdateProductCommand command, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
