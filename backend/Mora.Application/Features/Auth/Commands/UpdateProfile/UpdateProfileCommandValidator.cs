using FluentValidation;

namespace Mora.Application.Features.Auth;

public sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.FullName).MaximumLength(150).When(x => x.FullName is not null);
        RuleFor(x => x.Email).EmailAddress().MaximumLength(256).When(x => x.Email is not null);
        RuleFor(x => x.Phone).MaximumLength(32).When(x => x.Phone is not null);
    }
}
