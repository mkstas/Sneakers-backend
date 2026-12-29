using Application.UseCases.Carts.Commands.Remove;
using Domain.Entities.Carts;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Carts;

/// <summary>
/// Endpoint to remove the specified cart.
/// </summary>
internal sealed class RemoveEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapDelete("carts",
            async (
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                httpContext.Request.Cookies.TryGetValue("anonymous_cart", out string? token);
                var command = new RemoveCommand(token ?? "");
                _ = await sender.Send(command, cancellationToken);

                httpContext.Response.Cookies.Delete("anonymous_cart");

                return TypedResults.NoContent();
            })
        .AllowAnonymous()
        .WithTags(nameof(Cart))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
