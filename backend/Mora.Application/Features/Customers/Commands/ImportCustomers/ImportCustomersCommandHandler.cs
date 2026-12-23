using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public sealed class ImportCustomersCommandHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher)
    : IRequestHandler<ImportCustomersCommand, ImportCustomersResponse>
{
    public async Task<ImportCustomersResponse> Handle(
        ImportCustomersCommand request,
        CancellationToken cancellationToken)
    {
        var existingEmails = (await db.Users
            .AsNoTracking()
            .Select(u => u.Email.ToLower())
            .ToListAsync(cancellationToken))
            .ToHashSet();

        var created = new List<User>();
        var skipped = 0;

        foreach (var item in request.Customers)
        {
            var email = item.Email?.Trim().ToLowerInvariant() ?? string.Empty;
            var fullName = item.FullName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(fullName) || existingEmails.Contains(email))
            {
                skipped++;
                continue;
            }

            existingEmails.Add(email);
            var status = string.Equals(item.Status, "suspended", StringComparison.OrdinalIgnoreCase)
                ? UserStatus.Suspended
                : UserStatus.Active;

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Phone = item.Phone?.Trim() ?? string.Empty,
                PasswordHash = passwordHasher.Hash("Mora@123"),
                Role = UserRole.Customer,
                Status = status,
                AvatarInitials = User.ComputeInitials(fullName),
                EmailVerified = false,
            };

            created.Add(user);
            db.Users.Add(user);
        }

        if (created.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        var summaries = created.Select(u => new CustomerSummaryResponse(
            u.Id,
            u.FullName,
            u.Email,
            u.Phone,
            u.Status.ToApiString(),
            0,
            0m,
            null,
            u.CreatedAt)).ToList();

        return new ImportCustomersResponse(created.Count, skipped, summaries);
    }
}
