using Mediator;

namespace Application.UseCases.Carts.Commands.Create;

/// <summary>
/// Command to create a cart.
/// </summary>
public sealed record CreateCommand : IRequest<CreateCartResponse>;
