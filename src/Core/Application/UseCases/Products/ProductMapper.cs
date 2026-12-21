using Application.UseCases.Products.Commands.Create;
using Domain.Entities.Products;

namespace Application.UseCases.Products;

/// <summary>
/// Provides mapping methods for <see cref="Product"/>.
/// </summary>
internal static class ProductMapper
{
    /// <summary>
    /// Converts <paramref name="product"/> into a <see cref="ProductResponse"/>.
    /// </summary>
    /// <param name="product"><see cref="Product"/> to create a <see cref="ProductResponse"/>.</param>
    /// <returns>A new <see cref="ProductResponse"/> instance.</returns>
    public static ProductResponse ToProductResponse(this Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.ImageUrl);
    }

    /// <summary>
    /// Converts <paramref name="command"/> into a <see cref="Product"/>.
    /// </summary>
    /// <param name="command">Command to create a <see cref="Product"/>.</param>
    /// <returns>A new <see cref="Product"/> instance.</returns>
    public static Product ToProduct(this CreateCommand command)
    {
        return new Product(
            command.Name,
            command.Price,
            command.ImageUrl);
    }
}
