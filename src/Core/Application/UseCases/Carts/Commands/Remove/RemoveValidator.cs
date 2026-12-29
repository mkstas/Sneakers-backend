using FluentValidation;

namespace Application.UseCases.Carts.Commands.Remove;

/// <summary>
/// Validates <see cref="RemoveCommand"/>.
/// </summary>
internal sealed class RemoveValidator : AbstractValidator<RemoveCommand>
{
    public RemoveValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.");
    }
}
