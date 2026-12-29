using FluentValidation;

namespace Application.UseCases.Carts.Commands.RemoveItem;

/// <summary>
/// Validates <see cref="RemoveItemCommand"/>.
/// </summary>
internal sealed class RemoveItemValidator : AbstractValidator<RemoveItemCommand>
{
    public RemoveItemValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product id is required.");
    }
}
