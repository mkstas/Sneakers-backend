using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

/// <summary>
/// <see cref="Product"/> entity configuration.
/// </summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);

        builder.HasIndex(p => p.Name).IsUnique();

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(60)
            .HasColumnName("name");

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnName("price")
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.ImageUrl)
            .HasDefaultValue(null)
            .HasColumnName("image_url");

        builder.Property(r => r.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(r => r.UpdatedAt)
            .HasDefaultValue(null)
            .HasColumnName("updated_at");
    }
}
