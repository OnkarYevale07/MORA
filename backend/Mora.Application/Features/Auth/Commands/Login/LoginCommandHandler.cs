using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Auth;

public sealed class LoginCommandHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtService,
    ICurrentUserService currentUser,
    ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for email {Email} from {Ip}", normalizedEmail, currentUser.ClientIp);
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (user.Status == UserStatus.Suspended)
        {
            logger.LogWarning("Suspended user {UserId} attempted login", user.Id);
            throw new ForbiddenAccessException("This account has been suspended. Please contact support.");
        }

        var refreshToken = jwtService.GenerateRefreshToken(user.Id, currentUser.ClientIp);
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(cancellationToken);

        var (accessToken, expiresAtUtc) = jwtService.GenerateAccessToken(user);
        logger.LogInformation("User {UserId} ({Role}) signed in successfully", user.Id, user.Role);

        return new AuthResult(accessToken, expiresAtUtc, refreshToken.Token, refreshToken.ExpiresAtUtc, user.ToResponse());
    }
}
