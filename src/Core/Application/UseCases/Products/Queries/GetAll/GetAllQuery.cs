using Mediator;

namespace Application.UseCases.Products.Queries.GetAll;

/// <summary>
/// Query to get all products.
/// </summary>
public sealed record GetAllQuery : IRequest<IReadOnlyList<ProductResponse>>;
