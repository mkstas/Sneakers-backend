using Application.UseCases.Products.Commands.Create;
using Contracts.Products;

namespace WebApi.Mappers;

/// <summary>
///
/// </summary>
internal static class ProductsMapper
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static CreateCommand ToCreateCommand(this CreateProductRequest request)
        => new(request.Name, request.Price, request.ImageUrl);
}
