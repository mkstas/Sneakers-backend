using Application.Abstractions.CacheService;
using Application.Abstractions.SecurityService;
using Domain.Exceptions.Cart;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Carts.Commands.Remove;

/// <summary>
/// Handles <see cref="RemoveCommand"/> and returns a <see cref="RemoveCartResponse"/>.
/// </summary>
internal sealed class RemoveHandler(
    IValidator<RemoveCommand> validator,
    ITokenGenerator tokenGenerator,
    ICacheService cacheService) : IRequestHandler<RemoveCommand, RemoveCartResponse>
{
    /// <inheritdoc />
    public async ValueTask<RemoveCartResponse> Handle(RemoveCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var hashedToken = tokenGenerator.ComputeTokenHash(command.Token);

        _ = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(hashedToken))
            ?? throw new CartNotFoundException(hashedToken);

        await cacheService.RemoveAsync(CacheKeys.CartByToken(hashedToken));

        return new RemoveCartResponse();
    }
}
