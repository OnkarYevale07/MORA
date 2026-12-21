using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class UpdateReturnStatusEndpoint
{
    public static RouteGroupBuilder MapUpdateReturnStatusEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{id:long}/status", async (
            long id, UpdateReturnStatusRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update return request status")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
