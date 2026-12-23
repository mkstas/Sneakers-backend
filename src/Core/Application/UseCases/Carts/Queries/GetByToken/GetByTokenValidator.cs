using FluentValidation;

namespace Application.UseCases.Carts.Queries.GetByToken;

/// <summary>
/// Validates <see cref="GetByTokenQuery"/>.
/// </summary>
internal sealed class GetByTokenValidator : AbstractValidator<GetByTokenQuery>
{
    public GetByTokenValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token id is required.");
    }
}
