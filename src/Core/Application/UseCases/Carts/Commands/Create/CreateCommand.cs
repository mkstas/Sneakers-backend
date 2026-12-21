using Mediator;

namespace Application.UseCases.Carts.Commands.Create;

/// <summary>
/// Command to create a cart.
/// </summary>
/// <param name="Token">Anonymous cart token.</param>
public sealed record CreateCommand(
    string? Token) : IRequest<CartResponse>;
