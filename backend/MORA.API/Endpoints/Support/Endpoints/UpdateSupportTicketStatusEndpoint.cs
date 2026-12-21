using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class UpdateSupportTicketStatusEndpoint
{
    public static RouteGroupBuilder MapUpdateSupportTicketStatusEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/tickets/{id:long}/status", async (
            long id, UpdateTicketStatusRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update support ticket status")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
