using Application.UseCases.Products;
using Contracts.Products;
using Domain.Entities.Products;
using Mediator;
using WebApi.Abstractions;
using WebApi.Mappers;

namespace WebApi.Endpoints.Products;

/// <summary>
/// Endpoint to create a product.
/// </summary>
internal sealed class CreateEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapPost("products",
            async (
                CreateProductRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var product = await sender.Send(request.ToCreateCommand(), cancellationToken);

                return TypedResults.Created($"products/{product.Id}", product);
            })
        .AllowAnonymous()
        .WithTags(nameof(Product))
        .Produces<ProductResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);
    }
}
