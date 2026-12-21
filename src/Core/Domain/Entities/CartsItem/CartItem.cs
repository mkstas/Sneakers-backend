using Domain.Entities.Carts;
using Domain.Entities.Products;

namespace Domain.Entities.CartsItem;

/// <summary>
/// Represents a cart prodcut.
/// </summary>
public sealed class CartItem : EntityBase
{
    /// <summary>
    /// The unique cart identifier.
    /// </summary>
    public Guid CartId { get; init; }

    /// <summary>
    /// The unique product identifier.
    /// </summary>
    public Guid ProductId { get; init; }

    /// <summary>
    /// The cart the cart item belongs to.
    /// </summary>
    public Cart Cart { get; init; } = null!;

    /// <summary>
    /// The product the cart item belongs to.
    /// </summary>
    public Product Product { get; init; } = null!;
}
