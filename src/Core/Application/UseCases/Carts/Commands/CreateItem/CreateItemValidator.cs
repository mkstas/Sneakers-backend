using FluentValidation;

namespace Application.UseCases.Carts.Commands.CreateItem;

/// <summary>
/// Validates <see cref="CreateItemCommand"/>.
/// </summary>
internal sealed class CreateItemValidator : AbstractValidator<CreateItemCommand>
{
    public CreateItemValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product id is required.");
    }
}
