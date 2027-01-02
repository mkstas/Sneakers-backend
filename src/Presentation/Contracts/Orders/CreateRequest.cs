namespace Contracts.Orders;

/// <summary>
/// Request to create an order.
/// </summary>
/// <param name="Name">The customer name.</param>
/// <param name="PhoneNumber">The customer phone number.</param>
public sealed record CreateRequest(
    string Name,
    string PhoneNumber);
