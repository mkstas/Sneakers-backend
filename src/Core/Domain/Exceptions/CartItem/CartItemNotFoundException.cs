namespace Domain.Exceptions.CartItem;

/// <summary>
/// Thrown when the specified cart item is not found.
/// </summary>
/// <param name="cartItemId">The cart item identifier.</param>
public sealed class CartItemNotFoundException(Guid cartItemId)
    : ConflictException($"Cart item with id: {cartItemId} not found.");
