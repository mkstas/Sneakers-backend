using Application.UseCases.Carts.Commands.Create;
using Domain.Entities.Carts;
using Domain.Entities.Products;

namespace Application.UseCases.Carts;

/// <summary>
/// Provides mapping methods for <see cref="Cart"/>.
/// </summary>
internal static class CartMapper
{
    /// <summary>
    /// Converts <paramref name="cart"/> into a <see cref="CreateCartResponse"/>.
    /// </summary>
    /// <param name="cart"><see cref="Cart"/> to create a <see cref="CreateCartResponse"/>.</param>
    /// <param name="token">The anonymous token.</param>
    /// <returns>A new <see cref="CreateCartResponse"/> instance.</returns>
    public static CreateCartResponse ToCreateCartResponse(this Cart cart, string token)
    {
        return new CreateCartResponse(
            token,
            new CartResponse(cart.Id, []));
    }

    /// <summary>
    /// Converts <paramref name="product"/> into a <see cref="CartItemResponse"/>.
    /// </summary>
    /// <param name="product"><see cref="Product"/> to create a <see cref="CartItemResponse"/>.</param>
    /// <returns>A new <see cref="CartItemResponse"/> instance.</returns>
    public static CartItemResponse ToCartItemResponse(this Product product)
    {
        return new CartItemResponse(
            product.Id,
            product.Name,
            product.Price,
            product.ImageUrl);
    }

    /// <summary>
    /// Converts <paramref name="command"/> into a <see cref="Cart"/>.
    /// </summary>
    /// <param name="command">Command to create a <see cref="Cart"/>.</param>
    /// <returns>A new <see cref="Cart"/> instance.</returns>
    public static Cart ToCreateCart(this CreateCommand command)
    {
        return new Cart();
    }
}
