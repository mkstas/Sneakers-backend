using Application.Abstractions.Repositories;
using Domain.Exceptions.Order;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Orders.Queries.GetById;

/// <summary>
/// Handles <see cref="GetByIdQuery"/> and returns the specified <see cref="OrderResponse"/>.
/// </summary>
internal sealed class GetByIdHandler(
    IValidator<GetByIdQuery> validator,
    IOrderRepository orderRepository) : IRequestHandler<GetByIdQuery, OrderResponse>
{
    /// <inheritdoc />
    public async ValueTask<OrderResponse> Handle(GetByIdQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken);

        var order = await orderRepository.GetByIdAsync(query.OrderId, cancellationToken)
            ?? throw new OrderNotFoundException(query.OrderId);

        return order.ToOrderResponse();
    }
}
