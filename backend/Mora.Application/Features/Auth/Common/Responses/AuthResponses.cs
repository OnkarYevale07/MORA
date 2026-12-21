namespace Mora.Application.Features.Auth;

public sealed record UserResponse(
    long Id,
    string FullName,
    string Email,
    string Phone,
    string Role,
    string AvatarInitials,
    bool EmailVerified,
    bool NewsletterOptIn,
    bool OrderSmsAlerts,
    DateTime CreatedAt);

public sealed record AuthResult(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    UserResponse User);

public sealed record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    UserResponse User);
