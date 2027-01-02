namespace Domain.Entities.Orders;

/// <summary>
/// Represents a user order.
/// </summary>
public sealed class Order(string name, string phoneNumber, decimal cost, string details) : EntityBase
{
    /// <summary>
    /// The customer name.
    /// </summary>
    public string Name { get; init; } = name;

    /// <summary>
    /// The customer phone number.
    /// </summary>
    public string PhoneNumber { get; init; } = phoneNumber;

    /// <summary>
    /// The total order cost.
    /// </summary>
    public decimal Cost { get; init; } = cost;

    /// <summary>
    /// The list of order items.
    /// </summary>
    public string Details { get; init; } = details;
}
