using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Auth;

public static class AuthMapperExtensions
{
    public static UserResponse ToResponse(this User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Phone,
        user.Role.ToApiString(),
        user.AvatarInitials,
        user.EmailVerified,
        user.NewsletterOptIn,
        user.OrderSmsAlerts,
        user.CreatedAt);

    public static AuthResponse ToAuthResponse(this AuthResult result) =>
        new(result.AccessToken, result.ExpiresAtUtc, result.User);

    public static RegisterCommand ToCommand(this RegisterRequest req) =>
        new(req.FullName, req.Email, req.Phone, req.Password);

    public static LoginCommand ToCommand(this LoginRequest req) =>
        new(req.Email, req.Password);

    public static ForgotPasswordCommand ToCommand(this ForgotPasswordRequest req) =>
        new(req.Email);

    public static UpdateProfileCommand ToUpdate(this UpdateProfileRequest req) =>
        new(req.FullName, req.Email, req.Phone, req.NewsletterOptIn, req.OrderSmsAlerts);

    public static ChangePasswordCommand ToCommand(this ChangePasswordRequest req) =>
        new(req.CurrentPassword, req.NewPassword);
}
