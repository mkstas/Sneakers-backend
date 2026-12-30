using Application.Abstractions.CacheService;
using Application.Abstractions.SecurityService;
using Domain.Exceptions.Cart;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Carts.Commands.RemoveItem;

/// <summary>
/// Handles <see cref="RemoveItemCommand"/> and returns a <see cref="RemoveCartItemResponse"/>.
/// </summary>
internal sealed class RemoveItemHandler(
    IValidator<RemoveItemCommand> validator,
    ITokenGenerator tokenGenerator,
    ICacheService cacheService) : IRequestHandler<RemoveItemCommand, RemoveCartItemResponse>
{
    /// <inheritdoc />
    public async ValueTask<RemoveCartItemResponse> Handle(RemoveItemCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var hashedToken = tokenGenerator.ComputeTokenHash(command.Token);

        var storedCart = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(hashedToken))
            ?? throw new CartNotFoundException(hashedToken);

        var updatedCart = storedCart with
        {
            Items = [.. storedCart.Items.Where(i => i.Id != command.ProductId)]
        };

        await cacheService.SetAsync(CacheKeys.CartByToken(hashedToken), updatedCart, TimeSpan.FromDays(7));

        return new RemoveCartItemResponse();
    }
}
