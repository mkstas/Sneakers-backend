using Domain.Entities.Orders;
using Mediator;

namespace Application.UseCases.Orders.Queries.GetById;

/// <summary>
/// Query to get the specified order by its identifier.
/// </summary>
/// <param name="OrderId">The <see cref="Order"/> identifier.</param>
public sealed record GetByIdQuery(Guid OrderId) : IRequest<OrderResponse>;
