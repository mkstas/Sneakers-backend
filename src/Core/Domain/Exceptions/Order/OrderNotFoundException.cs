namespace Domain.Exceptions.Order;

/// <summary>
/// Thrown when the specified order is not found.
/// </summary>
/// <param name="orderId">The order identifier.</param>
public sealed class OrderNotFoundException(Guid orderId)
    : NotFoundException($"Order with id: {orderId} not found.");
