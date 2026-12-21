using FluentValidation;

namespace Mora.Application.Features.Reviews;

public sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();

        RuleFor(x => x.Rating).InclusiveBetween(1, 5);

        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);

        RuleFor(x => x.Comment).NotEmpty().MaximumLength(2000);
    }
}
