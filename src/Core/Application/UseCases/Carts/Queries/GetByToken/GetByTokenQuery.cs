using Mediator;

namespace Application.UseCases.Carts.Queries.GetByToken;

/// <summary>
/// Query to get the specified cart by its anonymous token.
/// </summary>
/// <param name="Token">The anonymous token.</param>
public sealed record GetByTokenQuery(string Token) : IRequest<CartResponse>;
