using Application.UseCases.Products;
using Application.UseCases.Products.Queries.GetAll;
using Domain.Entities.Products;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Products;

/// <summary>
/// Endpoint to get all products.
/// </summary>
internal sealed class GetAllEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet("products",
            async (ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetAllQuery();
                var products = await sender.Send(query, cancellationToken);

                return TypedResults.Ok(products);
            })
        .AllowAnonymous()
        .WithTags(nameof(Product))
        .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);
    }
}
