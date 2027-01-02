using FluentValidation;

namespace Application.UseCases.Orders.Commands.Create;

/// <summary>
/// Validates <see cref="CreateCommand"/>.
/// </summary>
internal sealed class CreateValidator : AbstractValidator<CreateCommand>
{
    public CreateValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(60).WithMessage("Name must be less than 60 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Length(12).WithMessage("Phone number must be equal 12 characters.");
    }
}
