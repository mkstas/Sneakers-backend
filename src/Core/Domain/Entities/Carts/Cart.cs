using Domain.Entities.Products;

namespace Domain.Entities.Carts;

/// <summary>
/// Represents a user shopping cart.
/// </summary>
public sealed class Cart : EntityBase
{
    /// <summary>
    /// The collection of prtoduct ids in the shopping cart.
    /// </summary>
    public IReadOnlyList<Product> Items { get; private set; } = [];
}
