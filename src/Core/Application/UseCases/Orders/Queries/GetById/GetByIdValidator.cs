using FluentValidation;

namespace Application.UseCases.Orders.Queries.GetById;

/// <summary>
/// Validates <see cref="GetByIdQuery"/>.
/// </summary>
internal sealed class GetByIdValidator : AbstractValidator<GetByIdQuery>
{
    public GetByIdValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Order id is required.");
    }
}
