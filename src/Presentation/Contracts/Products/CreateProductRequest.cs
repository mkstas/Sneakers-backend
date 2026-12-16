namespace Contracts.Products;

/// <summary>
/// Request to create a product.
/// </summary>
/// <param name="Name">The product name.</param>
/// <param name="Price">The product price.</param>
/// <param name="ImageUrl">The product image URL.</param>
public sealed record CreateProductRequest(
    string Name,
    decimal Price,
    string? ImageUrl);
