using Application.Abstractions.CacheService;
using Application.Abstractions.SecurityService;
using Domain.Exceptions.Cart;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Carts.Queries.GetByToken;

/// <summary>
/// Handles <see cref="GetByTokenQuery"/> and returns the specified <see cref="CartResponse"/>.
/// </summary>
internal sealed class GetByTokenHandler(
    ICacheService cacheService,
    ITokenGenerator tokenGenerator,
    IValidator<GetByTokenQuery> validator) : IRequestHandler<GetByTokenQuery, CartResponse>
{
    /// <inheritdoc />
    public async ValueTask<CartResponse> Handle(GetByTokenQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken);

        var hashedToken = tokenGenerator.ComputeTokenHash(query.Token);

        var storedCart = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(hashedToken))
            ?? throw new CartNotFoundException(hashedToken);

        return storedCart;
    }
}
