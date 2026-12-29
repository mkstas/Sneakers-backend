using Mediator;

namespace Application.UseCases.Carts.Commands.Remove;

/// <summary>
/// Command to remove a cart.
/// </summary>
/// <param name="Token">The anonymous cart token.</param>
public sealed record RemoveCommand(
    string Token) : IRequest<RemoveCartResponse>;
