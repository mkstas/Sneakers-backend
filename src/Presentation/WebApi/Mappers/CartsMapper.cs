using Application.UseCases.Carts.Commands.Create;
using Application.UseCases.Carts.Commands.CreateItem;
using Contracts.Carts;

namespace WebApi.Mappers;

/// <summary>
/// Provides mapping methods for cart requests.
/// </summary>
internal static class CartsMapper
{
    /// <summary>
    /// Converts <paramref name="request"/> into a <see cref="CreateCommand"/>.
    /// </summary>
    /// <param name="request"><see cref="CreateRequest"/> to create a <see cref="CreateCommand"/>.</param>
    /// <returns>A new <see cref="CreateCommand"/> instance.</returns>
    public static CreateCommand ToCreateCommand(this CreateRequest request)
    {
        return new CreateCommand();
    }

    /// <summary>
    /// Converts <paramref name="request"/> into a <see cref="CreateItemCommand"/>.
    /// </summary>
    /// <param name="request"><see cref="CreateItemRequest"/> to create a <see cref="CreateItemCommand"/>.</param>
    /// <param name="token">The anonymous cart token.</param>
    /// <returns>A new <see cref="CreateItemCommand"/> instance.</returns>
    public static CreateItemCommand ToCreateItemCommand(this CreateItemRequest request, string token)
    {
        return new CreateItemCommand(
            token,
            request.ProductId);
    }
}
