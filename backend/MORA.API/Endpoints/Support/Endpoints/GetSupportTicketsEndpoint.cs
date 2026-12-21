using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetSupportTicketsEndpoint
{
    public static RouteGroupBuilder MapGetSupportTicketsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/tickets", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetSupportTicketsQuery(), ct)))
        .WithSummary("List support tickets")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
