namespace Domain.Exceptions.CartItem;

/// <summary>
/// Thrown when the specified cart item already exists.
/// </summary>
/// <param name="productId">The unique product identifier.</param>
public sealed class CartItemAlreadyExistsException(Guid productId)
    : ConflictException($"Cart item with product id: {productId} already exists.");
