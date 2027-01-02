using System.Text.Json;
using Application.UseCases.Carts;
using Application.UseCases.Orders.Commands.Create;
using Domain.Entities.Orders;

namespace Application.UseCases.Orders;

/// <summary>
/// Provides mapping methods for <see cref="Order"/>.
/// </summary>
internal static class OrderMapper
{
    /// <summary>
    /// Converts <paramref name="order"/> into a <see cref="OrderResponse"/>.
    /// </summary>
    /// <param name="order"><see cref="Order"/> to create a <see cref="OrderResponse"/>.</param>
    /// <returns>A new <see cref="OrderResponse"/> instance.</returns>
    public static OrderResponse ToOrderResponse(this Order order)
    {
        return new OrderResponse(
            order.Id,
            order.Name,
            order.PhoneNumber,
            order.Cost,
            JsonSerializer.Deserialize<IReadOnlyList<CartItemResponse>>(order.Details) ?? []);
    }

    /// <summary>
    /// Converts <paramref name="command"/> into a <see cref="Order"/>.
    /// </summary>
    /// <param name="command">Command to create a <see cref="Order"/>.</param>
    /// <returns>A new <see cref="Order"/> instance.</returns>
    public static Order ToOrder(this CreateCommand command, IReadOnlyList<CartItemResponse> items)
    {
        return new Order(
            command.Name,
            command.PhoneNumber,
            items.Sum(i => i.Price),
            JsonSerializer.Serialize(items));
    }
}
