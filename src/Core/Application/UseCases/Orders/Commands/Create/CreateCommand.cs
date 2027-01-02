using Domain.Entities.Products;
using Mediator;

namespace Application.UseCases.Orders.Commands.Create;

/// <summary>
/// Command to create an order.
/// </summary>
/// <param name="Token">The anonymous cart token.</param>
/// <param name="Name">The customer name.</param>
/// <param name="PhoneNumber">The customer phone number.</param>
public sealed record CreateCommand(
    string Token,
    string Name,
    string PhoneNumber) : IRequest<OrderResponse>;
