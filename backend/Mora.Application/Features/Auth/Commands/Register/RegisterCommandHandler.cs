using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Auth;

public sealed class RegisterCommandHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtService,
    ICurrentUserService currentUser,
    ILogger<RegisterCommandHandler> logger) : IRequestHandler<RegisterCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
            throw new ConflictException($"An account with email '{normalizedEmail}' already exists.");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            Phone = request.Phone.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = UserRole.Customer,
            Status = UserStatus.Active,
            AvatarInitials = User.ComputeInitials(request.FullName),
            EmailVerified = false,
            NewsletterOptIn = true,
            OrderSmsAlerts = true
        };

        var refreshToken = jwtService.GenerateRefreshToken(user.Id, currentUser.ClientIp);
        user.RefreshTokens.Add(refreshToken);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        var (accessToken, expiresAtUtc) = jwtService.GenerateAccessToken(user);
        logger.LogInformation("Registered new customer {UserId} ({Email})", user.Id, user.Email);

        return new AuthResult(accessToken, expiresAtUtc, refreshToken.Token, refreshToken.ExpiresAtUtc, user.ToResponse());
    }
}
