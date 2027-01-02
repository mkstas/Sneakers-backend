using Application.UseCases.Carts;

namespace Application.UseCases.Orders;

/// <summary>
/// Represents an order response.
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="Name">The customer name.</param>
/// <param name="PhoneNumber">The customer phone number.</param>
/// <param name="Cost">The total order cost.</param>
/// <param name="Details">The list of order items.</param>
public sealed record OrderResponse(
    Guid Id,
    string Name,
    string PhoneNumber,
    decimal Cost,
    IReadOnlyList<CartItemResponse> Details);
