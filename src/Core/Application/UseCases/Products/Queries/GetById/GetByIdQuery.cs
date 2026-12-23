using Domain.Entities.Products;
using Mediator;

namespace Application.UseCases.Products.Queries.GetById;

/// <summary>
/// Query to get the specified product by its identifier.
/// </summary>
/// <param name="ProductId">The <see cref="Product"/> identifier.</param>
public sealed record GetByIdQuery(Guid ProductId) : IRequest<ProductResponse>;
