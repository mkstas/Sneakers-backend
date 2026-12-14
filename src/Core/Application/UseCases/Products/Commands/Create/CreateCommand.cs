using Mediator;

namespace Application.UseCases.Products.Commands.Create;

/// <summary>
/// The command to create product.
/// </summary>
/// <param name="Name">The product name.</param>
/// <param name="Price">The product price.</param>
/// <param name="ImageUrl">The product image URL.</param>
public sealed record CreateCommand(
    string Name,
    decimal Price,
    string? ImageUrl) : IRequest<ProductResponse>;
