using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class ImportCustomersEndpoint
{
    public static RouteGroupBuilder MapImportCustomersEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/import", async (
            ImportCustomersCommand command,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(command, ct)))
        .WithSummary("Bulk import customer accounts from CSV")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
