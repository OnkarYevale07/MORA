using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Auth;

public sealed class UpdateProfileCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<UpdateProfileCommand, UserResponse>
{
    public async Task<UserResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var user = await db.Users.GetByIdAsync(userId, cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            if (normalizedEmail != user.Email &&
                await db.Users.AnyAsync(u => u.Email == normalizedEmail && u.Id != userId, cancellationToken))
            {
                throw new ConflictException($"Email '{normalizedEmail}' is already in use.");
            }
            user.Email = normalizedEmail;
        }

        if (!string.IsNullOrWhiteSpace(request.FullName))
        {
            user.FullName = request.FullName.Trim();
            user.AvatarInitials = User.ComputeInitials(user.FullName);
        }

        if (!string.IsNullOrWhiteSpace(request.Phone))
            user.Phone = request.Phone.Trim();
        if (request.NewsletterOptIn.HasValue)
            user.NewsletterOptIn = request.NewsletterOptIn.Value;
        if (request.OrderSmsAlerts.HasValue)
            user.OrderSmsAlerts = request.OrderSmsAlerts.Value;

        await db.SaveChangesAsync(cancellationToken);
        return user.ToResponse();
    }
}
