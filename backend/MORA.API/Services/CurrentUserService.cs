using System.Security.Claims;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;

namespace Mora.API.Services;

/// <summary>
/// Reads the current authenticated user's claims and <see cref="UserRole"/> from <see cref="HttpContext"/>.
/// </summary>
public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public long? UserId
    {
        get
        {
            var sub = User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User?.FindFirstValue("sub");

            return long.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email) ?? User?.FindFirstValue("email");

    public UserRole? Role
    {
        get
        {
            var role = User?.FindFirstValue(ClaimTypes.Role) ?? User?.FindFirstValue("role");
            return EnumContractMapper.TryParseSnakeEnum<UserRole>(role, out var parsed) ? parsed : null;
        }
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public bool IsAdmin => Role == UserRole.Admin;

    public bool IsStaff => Role is UserRole.Admin or UserRole.CatalogManager or UserRole.Support;

    public bool IsCustomer => Role == UserRole.Customer;

    public bool IsInRole(params UserRole[] roles) => Role.HasValue && roles.Contains(Role.Value);

    public string? ClientIp => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
