namespace Domain.Exceptions.Cart;

/// <summary>
/// Thrown when the specified cart item is not found.
/// </summary>
/// <param name="token">The anonymous cart token.</param>
public sealed class CartNotFoundException(string token)
    : ConflictException($"Cart with token: {token} not found.");
