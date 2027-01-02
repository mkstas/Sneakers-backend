namespace Domain.Exceptions.Order;

/// <summary>
/// Throw when try to create an empty order.
/// </summary>
public sealed class CreateEmptyOrderException()
    : BadRequestException("Cannot create an empty order.");
