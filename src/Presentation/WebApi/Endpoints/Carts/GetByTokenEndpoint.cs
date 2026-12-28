using Application.UseCases.Carts.Queries.GetByToken;
using Domain.Entities.Carts;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Carts;

/// <summary>
/// Endpoint to get the specified cart.
/// </summary>
internal sealed class GetByTokenEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet("carts",
            async (
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                httpContext.Request.Cookies.TryGetValue("anonymous_cart", out string? token);
                var query = new GetByTokenQuery(token ?? "");
                var cart = await sender.Send(query, cancellationToken);

                return TypedResults.Ok(cart);
            })
        .AllowAnonymous()
        .WithTags(nameof(Cart))
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
