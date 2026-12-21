using Mora.Domain.Enums;

namespace Mora.Application.Common.Interfaces;

/// <summary>
/// Provides identity details and role helpers for the current authenticated request.
/// </summary>
public interface ICurrentUserService
{
    long? UserId { get; }
    string? Email { get; }
    UserRole? Role { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsStaff { get; }
    bool IsCustomer { get; }
    bool IsInRole(params UserRole[] roles);
    string? ClientIp { get; }
}
