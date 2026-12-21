namespace Mora.Application.Features.AdminAndStore;

public sealed record RoleDefinitionResponse(
    long Id,
    string Role,
    string Name,
    string Description,
    List<string> Permissions,
    int UserCount);
