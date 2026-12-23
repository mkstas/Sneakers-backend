using Application.UseCases.Carts;
using Contracts.Carts;
using Domain.Entities.Carts;
using Mediator;
using WebApi.Abstractions;
using WebApi.Mappers;

namespace WebApi.Endpoints.Carts;

/// <summary>
/// Endpoint to create a cart.
/// </summary>
internal sealed class CreateEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapPost("carts",
            async (
                CreateRequest request,
                ISender sender,
                HttpContext httpContext,
                CancellationToken cancellationToken) =>
            {
                var cart = await sender.Send(request.ToCreateCommand(), cancellationToken);

                httpContext.Response.Cookies.Append(
                    "anonymous_cart",
                    cart.Token,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = false,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddDays(7)
                    });

                return TypedResults.Created("carts", cart.Cart);
            })
        .AllowAnonymous()
        .WithTags(nameof(Cart))
        .Produces<CreateCartResponse>(StatusCodes.Status201Created);
    }
}
