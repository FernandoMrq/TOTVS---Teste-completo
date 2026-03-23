using FluentAssertions;
using Moq;
using ProductCatalog.Application.Abstractions;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Exceptions;
using ProductCatalog.Application.Services;
using ProductCatalog.Domain.Products;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Application.Tests;

public sealed class ProductApplicationServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductApplicationService _sut;

    public ProductApplicationServiceTests()
    {
        _sut = new ProductApplicationService(_repository.Object);
    }

    [Fact]
    public async Task CreateAsync_persists_product()
    {
        _repository.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CreateProductCommand("Keyboard", 199.9m, "Mechanical");
        var dto = await _sut.CreateAsync(command);

        dto.Name.Should().Be("Keyboard");
        dto.Price.Should().Be(199.9m);
        dto.Description.Should().Be("Mechanical");

        _repository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_throws_when_missing()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = async () => await _sut.GetByIdAsync(Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_applies_domain_changes()
    {
        var product = Product.Create(
            ProductName.Create("Old"),
            ProductPrice.Create(10m),
            ProductDescription.Create("Desc"));
        var id = product.Id;

        _repository.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _repository.Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateProductCommand(id, "New", 20m, "Updated");
        var dto = await _sut.UpdateAsync(command);

        dto.Name.Should().Be("New");
        dto.Price.Should().Be(20m);
        dto.Description.Should().Be("Updated");
    }

    [Fact]
    public async Task DeleteAsync_throws_when_missing()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = async () => await _sut.DeleteAsync(Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
