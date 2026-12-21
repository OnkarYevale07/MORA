using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Auth;

public sealed class ForgotPasswordCommandHandler(
    IApplicationDbContext db,
    ILogger<ForgotPasswordCommandHandler> logger) : IRequestHandler<ForgotPasswordCommand, string>
{
    public async Task<string> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var exists = await db.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            logger.LogInformation("Password reset requested for {Email}", normalizedEmail);
        }

        return "If an account exists for that email, password reset instructions have been sent.";
    }
}
