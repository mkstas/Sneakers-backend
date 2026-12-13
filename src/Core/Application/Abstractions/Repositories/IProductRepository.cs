using Domain.Entities.Product;

namespace Application.Abstractions.Repositories;

/// <summary>
/// Provides data access for <see cref="Product"/> entities.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="product">The product to create.</param>
    /// <returns>A task that contains the created <see cref="Product"/>.</returns>
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns products in the system
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>A task that contains list of <see cref="Product"/> in the system.</returns>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a <see cref="Product"/> by its identifier, or <c>null</c> if not found.
    /// </summary>
    /// <param name="productId">The <see cref="Product"/> identifier.</param>
    /// <returns>A task that contains the matching <see cref="Product"/> or <c>null</c> if none found.</returns>
    Task<Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default);
}
