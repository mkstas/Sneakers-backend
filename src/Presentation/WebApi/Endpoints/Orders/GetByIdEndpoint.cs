using Application.UseCases.Orders;
using Application.UseCases.Orders.Queries.GetById;
using Domain.Entities.Orders;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Orders;

/// <summary>
/// Endpoint to get the specified order.
/// </summary>
internal sealed class GetByIdEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet("orders/{orderId}",
            async (Guid orderId, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetByIdQuery(orderId);
                var order = await sender.Send(query, cancellationToken);

                return TypedResults.Ok(order);
            })
        .AllowAnonymous()
        .WithTags(nameof(Order))
        .Produces<OrderResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);
    }
}
