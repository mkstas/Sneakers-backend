using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

/// <summary>
/// <see cref="Order"/> entity configuration.
/// </summary>
internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasColumnName("id");

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(60)
            .HasColumnName("name");

        builder.Property(o => o.PhoneNumber)
            .IsRequired()
            .HasMaxLength(12)
            .HasColumnName("phone_number");

        builder.Property(o => o.Cost)
            .IsRequired()
            .HasColumnName("cost")
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.Details)
            .IsRequired()
            .HasColumnName("details");

        builder.Property(r => r.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(r => r.UpdatedAt)
            .HasDefaultValue(null)
            .HasColumnName("updated_at");
    }
}
