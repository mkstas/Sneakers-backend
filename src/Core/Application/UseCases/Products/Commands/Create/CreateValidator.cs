using FluentValidation;

namespace Application.UseCases.Products.Commands.Create;

/// <summary>
/// Validates <see cref="CreateCommand"/>.
/// </summary>
internal sealed class CreateValidator : AbstractValidator<CreateCommand>
{
    public CreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(60).WithMessage("Name must be less than 60 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.")
            .LessThan(decimal.MaxValue).WithMessage($"Price must be less than {decimal.MaxValue}.");
    }
}
