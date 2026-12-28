using Application.Abstractions.CacheService;
using Application.Abstractions.Repositories;
using Application.Abstractions.SecurityService;
using Domain.Exceptions.Cart;
using Domain.Exceptions.CartItem;
using Domain.Exceptions.Product;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Carts.Commands.CreateItem;

/// <summary>
/// Handles <see cref="CreateItemCommand"/> and returns a <see cref="CartItemResponse"/>.
/// </summary>
internal sealed class CreateItemHandler(
    IValidator<CreateItemCommand> validator,
    ICacheService cacheService,
    ITokenGenerator tokenGenerator,
    IProductRepository productRepository) : IRequestHandler<CreateItemCommand, CartItemResponse>
{
    /// <inheritdoc />
    public async ValueTask<CartItemResponse> Handle(CreateItemCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var hashedToken = tokenGenerator.ComputeTokenHash(command.Token);

        var storedCart = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(hashedToken))
            ?? throw new CartNotFoundException(hashedToken);

        if (storedCart.Items.Any(i => i.Id == command.ProductId))
            throw new CartItemAlreadyExistsException(command.ProductId);

        var product = await productRepository.GetByIdAsync(command.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(command.ProductId);

        var cartItem = product.ToCartItemResponse();

        var updatedCart = storedCart with
        {
            Items = [.. storedCart.Items, cartItem]
        };

        await cacheService.SetAsync(CacheKeys.CartByToken(hashedToken), updatedCart, TimeSpan.FromDays(7));

        return cartItem;
    }
}
