using Application.Abstractions.CacheService;
using Application.Abstractions.Repositories;
using Application.UseCases.Products;
using Application.UseCases.Products.Queries.GetAll;
using Mediator;

/// <summary>
/// Handles <see cref="GetAllQuery"/> and returns a list of <see cref="ProductResponse"/>.
/// </summary>
internal sealed class GetAllHandler(
    IProductRepository productRepository,
    ICacheService cacheService) : IRequestHandler<GetAllQuery, IReadOnlyList<ProductResponse>>
{
    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<ProductResponse>> Handle(GetAllQuery query, CancellationToken cancellationToken)
    {
        var cachedProducts = await cacheService.GetAsync<IReadOnlyList<ProductResponse>>(CacheKeys.ProductsAll);

        if (cachedProducts is not null)
            return cachedProducts;

        var products = (await productRepository.GetAllAsync(cancellationToken))
            .Select(p => p.ToProductResponse())
            .ToList();

        await cacheService.SetAsync(CacheKeys.ProductsAll, products, TimeSpan.FromDays(14));

        return products;
    }
}
