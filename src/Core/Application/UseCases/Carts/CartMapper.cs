using Domain.Entities.Carts;

namespace Application.UseCases.Carts;

/// <summary>
///
/// </summary>
internal static class CartMapper
{
    public static CartResponse ToCartResponse(this Cart cart)
    {
        return new CartResponse(cart.Token);
    }
}
