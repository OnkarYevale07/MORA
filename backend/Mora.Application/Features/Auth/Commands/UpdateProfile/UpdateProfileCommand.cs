using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record UpdateProfileCommand(
    string? FullName,
    string? Email,
    string? Phone,
    bool? NewsletterOptIn,
    bool? OrderSmsAlerts) : ICommand<UserResponse>;
