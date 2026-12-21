using Domain.Entities.CartsItem;

namespace Domain.Entities.Products;

/// <summary>
/// Represents a product within the system.
/// </summary>
public sealed class Product(string name, decimal price, string? imageUrl = null) : EntityBase
{
    /// <summary>
    /// The name of the product.
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// The price of the product.
    /// </summary>
    public decimal Price { get; private set; } = price;

    /// <summary>
    /// The image URL of the product.
    /// </summary>
    public string? ImageUrl { get; private set; } = imageUrl;

    /// <summary>
    /// The collection of items in the shopping cart.
    /// </summary>
    public ICollection<CartItem> CartItems { get; private set; } = new HashSet<CartItem>();
}
