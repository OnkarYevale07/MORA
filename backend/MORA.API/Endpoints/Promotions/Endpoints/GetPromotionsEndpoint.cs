using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetPromotionsEndpoint
{
    public static RouteGroupBuilder MapGetPromotionsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (bool activeOnly = false, ISender sender = null!, CancellationToken ct = default) =>
            Results.Ok(await sender.Send(new GetPromotionsQuery(activeOnly), ct)))
        .WithSummary("List promotions")
        .AllowAnonymous();

        return group;
    }
}
