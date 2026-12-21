using Domain.Entities.CartsItem;

namespace Domain.Entities.Carts;

/// <summary>
/// Represents a user shopping cart.
/// </summary>
public sealed class Cart(string token) : EntityBase
{
    /// <summary>
    /// Anonymous cart token.
    /// </summary>
    public string Token { get; init; } = token;

    /// <summary>
    /// The collection of items in the shopping cart.
    /// </summary>
    public ICollection<CartItem> CartItems { get; private set; } = new HashSet<CartItem>();
}
