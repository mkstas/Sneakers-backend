namespace Application.UseCases.Products;

/// <summary>
/// Represents a product response.
/// </summary>
/// <param name="Id">The product identifier.</param>
/// <param name="Name">The product name.</param>
/// <param name="Price">The product price.</param>
/// <param name="ImageUrl">The product image URL.</param>
public sealed record ProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    string? ImageUrl);
