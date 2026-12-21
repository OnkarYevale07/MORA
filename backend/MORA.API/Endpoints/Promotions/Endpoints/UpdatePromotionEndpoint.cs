using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class UpdatePromotionEndpoint
{
    public static RouteGroupBuilder MapUpdatePromotionEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SavePromotionRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update a promotion")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
