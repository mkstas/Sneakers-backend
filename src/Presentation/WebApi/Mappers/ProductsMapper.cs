using Application.UseCases.Products.Commands.Create;
using Contracts.Products;

namespace WebApi.Mappers;

/// <summary>
/// Provides mapping methods for product requests.
/// </summary>
internal static class ProductsMapper
{
    /// <summary>
    /// Converts <paramref name="request"/> into a <see cref="CreateCommand"/>.
    /// </summary>
    /// <param name="request"><see cref="CreateProductRequest"/> to create a <see cref="CreateCommand"/>.</param>
    /// <returns>A new <see cref="CreateCommand"/> instance.</returns>
    public static CreateCommand ToCreateCommand(this CreateProductRequest request)
    {
        return new CreateCommand(
            request.Name,
            request.Price,
            request.ImageUrl);
    }
}
