using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Reviews;

namespace Mora.API.Endpoints;

public static class UpdateReviewStatusEndpoint
{
    public static RouteGroupBuilder MapUpdateReviewStatusEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{id:long}/status", async (long id, UpdateReviewStatusRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Moderate review status")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
