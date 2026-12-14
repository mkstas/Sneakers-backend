using Mediator;

namespace Application.UseCases.Products.Queries.GetAll;

/// <summary>
/// Query to get list of <see cref="ProductResponse"/>.
/// </summary>
public sealed record GetAllQuery : IRequest<IReadOnlyList<ProductResponse>>;
