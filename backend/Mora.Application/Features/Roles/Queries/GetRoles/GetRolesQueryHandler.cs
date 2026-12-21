using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetRolesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetRolesQuery, IReadOnlyList<RoleDefinitionResponse>>
{
    public async Task<IReadOnlyList<RoleDefinitionResponse>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var counts = await db.Users.GroupBy(u => u.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Role, x => x.Count, cancellationToken);

        var roles = await db.RoleDefinitions.AsNoTracking().ToListAsync(cancellationToken);
        return roles.Select(r => r.ToResponse(counts.GetValueOrDefault(r.Role, 0))).ToList();
    }
}
