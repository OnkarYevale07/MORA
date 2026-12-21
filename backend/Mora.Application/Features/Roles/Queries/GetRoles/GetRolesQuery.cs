using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record GetRolesQuery : IQuery<IReadOnlyList<RoleDefinitionResponse>>;
