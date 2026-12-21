using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class TogglePromotionEndpoint
{
    public static RouteGroupBuilder MapTogglePromotionEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{id:long}/toggle", async (long id, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new TogglePromotionCommand(id), ct)))
        .WithSummary("Toggle promotion active state")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
