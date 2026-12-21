using FluentValidation;

namespace Mora.Application.Features.Catalog;

public sealed class SaveBrandCommandValidator : AbstractValidator<SaveBrandCommand>
{
    public SaveBrandCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(140);
    }
}
