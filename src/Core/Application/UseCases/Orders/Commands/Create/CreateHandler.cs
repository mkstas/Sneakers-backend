using Application.Abstractions;
using Application.Abstractions.CacheService;
using Application.Abstractions.Repositories;
using Application.Abstractions.SecurityService;
using Application.UseCases.Carts;
using Domain.Exceptions.Cart;
using Domain.Exceptions.Order;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Orders.Commands.Create;

/// <summary>
/// Handles <see cref="CreateCommand"/> and returns a <see cref="OrderResponse"/>.
/// </summary>
internal sealed class CreateHandler(
    IValidator<CreateCommand> validator,
    ITokenGenerator tokenGenerator,
    ICacheService cacheService,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateCommand, OrderResponse>
{
    /// <inheritdoc />
    public async ValueTask<OrderResponse> Handle(CreateCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var hashedToken = tokenGenerator.ComputeTokenHash(command.Token);

        var cart = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(hashedToken))
            ?? throw new CartNotFoundException(hashedToken);

        if (cart.Items.Count == 0)
            throw new CreateEmptyOrderException();

        var order = command.ToOrder(cart.Items);

        await orderRepository.CreateAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(CacheKeys.CartByToken(hashedToken));

        return order.ToOrderResponse();
    }
}
