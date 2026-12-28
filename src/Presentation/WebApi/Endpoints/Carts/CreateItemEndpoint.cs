using Application.UseCases.Carts;
using Contracts.Carts;
using Domain.Entities.Carts;
using Mediator;
using WebApi.Abstractions;
using WebApi.Mappers;

namespace WebApi.Endpoints.Carts;

/// <summary>
/// Endpoint to create a cart item.
/// </summary>
internal sealed class CreateItemEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapPost("carts/items",
            async (
                CreateItemRequest request,
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                httpContext.Request.Cookies.TryGetValue("anonymous_cart", out string? token);
                var cartItem = await sender.Send(request.ToCreateItemCommand(token ?? string.Empty), cancellationToken);

                return TypedResults.Created($"carts/items/{cartItem.Id}", cartItem);
            })
        .AllowAnonymous()
        .WithTags(nameof(Cart))
        .Produces<CartItemResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict);
    }
}
