using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Auth;

public sealed class RefreshTokenCommandHandler(
    IApplicationDbContext db,
    IJwtTokenService jwtService,
    ICurrentUserService currentUser,
    ILogger<RefreshTokenCommandHandler> logger) : IRequestHandler<RefreshTokenCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new UnauthorizedException("Refresh token is missing.");

        var existing = await db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);

        if (existing is null || !existing.IsActive)
        {
            logger.LogWarning("Invalid or expired refresh token used from {Ip}", currentUser.ClientIp);
            throw new UnauthorizedException("Refresh token is invalid or expired.");
        }

        if (existing.User.Status == UserStatus.Suspended)
            throw new ForbiddenAccessException("This account has been suspended.");

        var newRefreshToken = jwtService.GenerateRefreshToken(existing.UserId, currentUser.ClientIp);
        existing.RevokedAtUtc = DateTime.UtcNow;
        existing.ReplacedByToken = newRefreshToken.Token;

        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync(cancellationToken);

        var (accessToken, expiresAtUtc) = jwtService.GenerateAccessToken(existing.User);
        return new AuthResult(accessToken, expiresAtUtc, newRefreshToken.Token, newRefreshToken.ExpiresAtUtc, existing.User.ToResponse());
    }
}
