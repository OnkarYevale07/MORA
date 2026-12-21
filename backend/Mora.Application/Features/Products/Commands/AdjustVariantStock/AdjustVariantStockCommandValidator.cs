using FluentValidation;

namespace Mora.Application.Features.Catalog;

public sealed class AdjustVariantStockCommandValidator : AbstractValidator<AdjustVariantStockCommand>
{
    public AdjustVariantStockCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.VariantId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty();
    }
}
