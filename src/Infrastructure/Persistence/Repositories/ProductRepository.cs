using Application.Abstractions.Repositories;
using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

/// <summary>
/// <see cref="IProductRepository"/> implementation.
/// </summary>
internal sealed class ProductRepository(PersistenceContext context) : IProductRepository
{
    /// <inheritdoc />
    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(product, cancellationToken);

        return product;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
    }
}
