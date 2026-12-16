namespace Domain.Exceptions.Product;

/// <summary>
/// Thrown when the specified product is not found.
/// </summary>
/// <param name="productId">The product identifier.</param>
public sealed class ProductNotFoundException(Guid productId)
    : NotFoundException($"Product with id: {productId} not found.");
