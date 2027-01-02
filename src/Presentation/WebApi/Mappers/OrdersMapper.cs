using Application.UseCases.Orders.Commands.Create;
using Contracts.Orders;

namespace WebApi.Mappers;

/// <summary>
/// Provides mapping methods for orders requests.
/// </summary>
internal static class OrdersMapper
{
    /// <summary>
    /// Converts <paramref name="request"/> into a <see cref="CreateCommand"/>.
    /// </summary>
    /// <param name="request"><see cref="CreateRequest"/> to create a <see cref="CreateCommand"/>.</param>
    /// <param name="token">The anonymous cart token.</param>
    /// <returns>A new <see cref="CreateCommand"/> instance.</returns>
    public static CreateCommand ToCreateCommand(this CreateRequest request, string token)
    {
        return new CreateCommand(
            token,
            request.Name,
            request.PhoneNumber);
    }
}
