using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Products;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        // ValueConverter instead of ComplexProperty: InMemory provider does not support ComplexProperty.
        builder.Property(p => p.Name)
            .HasConversion(
                n => n.Value,
                s => ProductName.Create(s))
            .HasMaxLength(ProductName.MaxLength)
            .HasColumnName("Name");

        builder.Property(p => p.Price)
            .HasConversion(
                p => p.Amount,
                a => ProductPrice.Create(a))
            .HasColumnName("Price");

        builder.Property(p => p.Description)
            .HasConversion(
                d => d.Value,
                s => ProductDescription.Create(s))
            .HasMaxLength(ProductDescription.MaxLength)
            .HasColumnName("Description");
    }
}
