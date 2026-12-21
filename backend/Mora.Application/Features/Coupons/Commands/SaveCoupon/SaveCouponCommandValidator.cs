using FluentValidation;

namespace Mora.Application.Features.AdminAndStore;

public sealed class SaveCouponCommandValidator : AbstractValidator<SaveCouponCommand>
{
    public SaveCouponCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Value).GreaterThan(0);
        RuleFor(x => x.UsageLimit).GreaterThan(0);
    }
}
