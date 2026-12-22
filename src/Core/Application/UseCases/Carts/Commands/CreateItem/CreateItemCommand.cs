using Mediator;

namespace Application.UseCases.Carts.Commands.CreateItem;

/// <summary>
/// Command to create a cart item.
/// </summary>
/// <param name="Token">The anonymous cart token.</param>
/// <param name="ProductId">The product identifier.</param>
public sealed record CreateItemCommand(
    string Token,
    Guid ProductId) : IRequest<CartItemResponse>;
