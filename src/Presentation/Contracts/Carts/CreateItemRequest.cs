namespace Contracts.Carts;

/// <summary>
/// Request to create a cart item.
/// </summary>
/// <param name="ProductId">The product identifier.</param>
public sealed record CreateItemRequest(
    Guid ProductId);
