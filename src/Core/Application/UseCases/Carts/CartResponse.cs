namespace Application.UseCases.Carts;

/// <summary>
/// Represents a cart response.
/// </summary>
/// <param name="Id">The cart identifier.</param>
/// <param name="Items">The list of cart items.</param>
public sealed record CartResponse(
    Guid Id,
    IReadOnlyList<CartItemResponse> Items);

/// <summary>
/// Represents a create cart response.
/// </summary>
/// <param name="Token">The anonymous cart token.</param>
/// <param name="Cart">The created cart.</param>
public sealed record CreateCartResponse(
    string Token,
    CartResponse Cart);

/// <summary>
/// Represents a cart item response.
/// </summary>
/// <param name="Id">The cart item identifier.</param>
/// <param name="Name">The cart item name.</param>
/// <param name="Price">The cart item price.</param>
/// <param name="ImageUrl">The cart item image URL.</param>
public sealed record CartItemResponse(
    Guid Id,
    string Name,
    decimal Price,
    string? ImageUrl);

/// <summary>
/// Represents a remove cart response.
/// </summary>
public sealed record RemoveCartResponse();

/// <summary>
/// Represents a remove cart item response.
/// </summary>
public sealed record RemoveCartItemResponse();
