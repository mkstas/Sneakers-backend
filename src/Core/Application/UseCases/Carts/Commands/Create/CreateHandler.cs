using Application.Abstractions.CacheService;
using Domain.Entities.Carts;
using Mediator;

namespace Application.UseCases.Carts.Commands.Create;

internal sealed class CreateHandler(
    ICacheService cacheService) : IRequestHandler<CreateCommand, CartResponse>
{
    public async ValueTask<CartResponse> Handle(CreateCommand command, CancellationToken cancellationToken)
    {
        if (command.Token is not null)
        {
            var storedCart = await cacheService.GetAsync<CartResponse>(CacheKeys.CartByToken(command.Token));

            if (storedCart is not null)
                return storedCart;
        }

        var cart = new Cart("asdasd");

        return cart.ToCartResponse();
    }
}
