using Application.Abstractions.CacheService;
using Application.Abstractions.Repositories;
using Domain.Exceptions.Product;
using FluentValidation;
using Mediator;

namespace Application.UseCases.Products.Queries.GetById;

/// <summary>
/// Handles <see cref="GetByIdQuery"/> and returns the specified <see cref="ProductResponse"/>.
/// </summary>
internal sealed class GetByIdHandler(
    IProductRepository productRepository,
    ICacheService cacheService,
    IValidator<GetByIdQuery> validator) : IRequestHandler<GetByIdQuery, ProductResponse>
{
    /// <inheritdoc />
    public async ValueTask<ProductResponse> Handle(GetByIdQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken);

        var cacheKey = CacheKeys.ProductById(query.ProductId);
        var cachedProduct = await cacheService.GetAsync<ProductResponse>(cacheKey);

        if (cachedProduct is not null)
            return cachedProduct;

        var product = await productRepository.GetByIdAsync(query.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(query.ProductId);

        var productResponse = product.ToProductResponse();
        await cacheService.SetAsync(cacheKey, productResponse);

        return productResponse;
    }
}
