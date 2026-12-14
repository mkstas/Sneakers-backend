using Application.Abstractions;
using Application.Abstractions.CacheService;
using Application.Abstractions.Repositories;
using Domain.Exceptions.Product;
using FluentValidation;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Application.UseCases.Products.Commands.Create;

/// <summary>
/// Handles <see cref="CreateCommand"/> and returns a <see cref="ProductResponse"/>.
/// </summary>
internal sealed class CreateHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateCommand> validator,
    ICacheService cacheService) : IRequestHandler<CreateCommand, ProductResponse>
{
    /// <inheritdoc />
    public async ValueTask<ProductResponse> Handle(CreateCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var product = await productRepository.CreateAsync(command.ToProduct(), cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await cacheService.RemoveAsync(CacheKeys.ProductsAll);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
        {
            throw new ProductAlreadyExistsException(command.Name);
        }

        return product.ToProductResponse();
    }
}
