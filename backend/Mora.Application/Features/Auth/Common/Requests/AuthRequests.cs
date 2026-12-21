namespace Mora.Application.Features.Auth;

public sealed record RegisterRequest(string FullName, string Email, string Phone, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshTokenRequest(string? RefreshToken);
public sealed record ForgotPasswordRequest(string Email);
public sealed record UpdateProfileRequest(string? FullName, string? Email, string? Phone, bool? NewsletterOptIn, bool? OrderSmsAlerts);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
