using Application.Abstractions.Repositories;
using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

/// <summary>
/// <see cref="IOrderRepository"/> implementation.
/// </summary>
internal sealed class OrderRepository(PersistenceContext context) : IOrderRepository
{
    /// <inheritdoc />
    public async Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default)
    {
        await context.Orders.AddAsync(order, cancellationToken);

        return order;
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }
}
