using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class ToggleCustomerStatusEndpoint
{
    public static RouteGroupBuilder MapToggleCustomerStatusEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{id:long}/status", async (long id, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ToggleCustomerStatusCommand(id), ct)))
        .WithSummary("Toggle customer active/suspended status")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
