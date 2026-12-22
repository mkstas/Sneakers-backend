using Application.Abstractions.CacheService;
using Application.Abstractions.SecurityService;
using Mediator;

namespace Application.UseCases.Carts.Commands.Create;

/// <summary>
/// Handles <see cref="CreateCommand"/> and returns a <see cref="CreateCartResponse"/>.
/// </summary>
internal sealed class CreateHandler(
    ICacheService cacheService,
    ITokenGenerator tokenGenerator) : IRequestHandler<CreateCommand, CreateCartResponse>
{
    /// <inheritdoc />
    public async ValueTask<CreateCartResponse> Handle(CreateCommand command, CancellationToken cancellationToken)
    {
        var token = tokenGenerator.GenerateToken();
        var hashedToken = tokenGenerator.ComputeTokenHash(token);
        var cart = command.ToCreateCart();
        var response = cart.ToCreateCartResponse(token);

        await cacheService.SetAsync(CacheKeys.CartByToken(hashedToken), response.Cart, TimeSpan.FromDays(7));

        return response;
    }
}
