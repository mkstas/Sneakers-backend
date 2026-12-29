using Application.UseCases.Carts.Commands.RemoveItem;
using Domain.Entities.Carts;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Carts;

/// <summary>
/// Endpoint to remove the cart item of the specified cart.
/// </summary>
internal sealed class RemoveItemByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapDelete("carts/items/{cartItemId}",
            async (
                Guid cartItemId,
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                httpContext.Request.Cookies.TryGetValue("anonymous_cart", out string? token);
                var command = new RemoveItemCommand(token ?? "", cartItemId);
                _ = await sender.Send(command, cancellationToken);

                return TypedResults.NoContent();
            })
        .AllowAnonymous()
        .WithTags(nameof(Cart))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
