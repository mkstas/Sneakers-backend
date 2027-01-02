using Application.Abstractions;
using Domain.Entities;
using Domain.Entities.Orders;
using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

/// <summary>
/// Represents the database context.
/// </summary>
/// <param name="options">The options to configure the database context.</param>
internal sealed class PersistenceContext(DbContextOptions<PersistenceContext> options) : DbContext(options), IUnitOfWork
{
    /// <summary>
    /// The set of products.
    /// </summary>
    public DbSet<Product> Products { get; init; }

    /// <summary>
    /// The set of orders.
    /// </summary>
    public DbSet<Order> Orders { get; init; }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersistenceContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<EntityBase>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(ct);
    }
}
