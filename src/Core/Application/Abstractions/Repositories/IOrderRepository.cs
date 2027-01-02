using Domain.Entities.Orders;

namespace Application.Abstractions.Repositories;

/// <summary>
/// Provides data access for <see cref="Order"/> entities.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="order">The order to create.</param>
    /// <returns>A task that contains the created <see cref="Order"/>.</returns>
    Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an <see cref="Order"/> by its identifier, or <c>null</c> if not found.
    /// </summary>
    /// <param name="orderId">The <see cref="Order"/> identifier.</param>
    /// <returns>A task that contains the matching <see cref="Order"/>, or <c>null</c> if none found.</returns>
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);
}
