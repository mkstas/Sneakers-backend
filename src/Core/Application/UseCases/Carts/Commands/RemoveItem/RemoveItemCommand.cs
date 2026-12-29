using Mediator;

namespace Application.UseCases.Carts.Commands.RemoveItem;

/// <summary>
/// Command to remove a cart item.
/// </summary>
/// <param name="Token">The anonymous cart token.</param>
/// <param name="ProductId">The product identifier.</param>
public sealed record RemoveItemCommand(
    string Token,
    Guid ProductId) : IRequest<RemoveCartItemResponse>;
