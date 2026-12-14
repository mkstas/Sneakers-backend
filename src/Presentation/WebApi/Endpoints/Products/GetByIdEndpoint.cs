using Application.UseCases.Products;
using Application.UseCases.Products.Queries.GetById;
using Domain.Entities.Product;
using Mediator;
using WebApi.Abstractions;

namespace WebApi.Endpoints.Products;

/// <summary>
/// Endpoint to get the specified product.
/// </summary>
internal sealed class GetByIdEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet("products/{productId:guid}",
            async (Guid productId, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetByIdQuery(productId);
                var product = await sender.Send(query, cancellationToken);

                return TypedResults.Ok(product);
            })
        .AllowAnonymous()
        .WithTags(nameof(Product))
        .Produces<ProductResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);
    }
}
