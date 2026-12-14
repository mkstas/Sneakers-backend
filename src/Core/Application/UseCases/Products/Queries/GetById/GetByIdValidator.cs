using FluentValidation;

namespace Application.UseCases.Products.Queries.GetById;

/// <summary>
/// Validates <see cref="GetByIdQuery"/>.
/// </summary>
internal sealed class GetByIdValidator : AbstractValidator<GetByIdQuery>
{
    public GetByIdValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product id is required.");
    }
}
