using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Auth;

public sealed class LogoutCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ILogger<LogoutCommandHandler> logger) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await db.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);

            if (token is not null && token.IsActive)
            {
                token.RevokedAtUtc = DateTime.UtcNow;
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        logger.LogInformation("User {UserId} logged out", currentUser.UserId);
    }
}
