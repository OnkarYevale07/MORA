using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class RoleMapperExtensions
{
    public static RoleDefinitionResponse ToResponse(this RoleDefinition r, int userCount) => new(
        r.Id, r.Role.ToApiString(), r.Name, r.Description, r.Permissions, userCount);
}
