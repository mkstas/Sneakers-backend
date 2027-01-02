using Application.UseCases.Orders;
using Contracts.Orders;
using Domain.Entities.Orders;
using Mediator;
using WebApi.Abstractions;
using WebApi.Mappers;

namespace WebApi.Endpoints.Orders;

/// <summary>
/// Endpoint to create an order.
/// </summary>
internal sealed class CreateEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapPost("orders",
            async (
                CreateRequest request,
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                httpContext.Request.Cookies.TryGetValue("anonymous_cart", out string? token);
                var order = await sender.Send(request.ToCreateCommand(token ?? string.Empty), cancellationToken);

                httpContext.Response.Cookies.Delete("anonymous_cart");

                return TypedResults.Created($"orders/{order.Id}", order);
            })
        .AllowAnonymous()
        .WithTags(nameof(Order))
        .Produces<OrderResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
