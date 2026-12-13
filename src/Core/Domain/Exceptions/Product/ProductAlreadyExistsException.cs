namespace Domain.Exceptions.Product;

/// <summary>
/// Thrown when the specified product already exists.
/// </summary>
/// <param name="productId">The product identifier.</param>
public sealed class ProductAlreadyExistsException(Guid productId)
    : ConflictException($"Product with id: {productId} already exists.");
