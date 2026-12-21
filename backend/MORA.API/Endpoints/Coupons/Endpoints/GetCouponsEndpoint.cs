using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetCouponsEndpoint
{
    public static RouteGroupBuilder MapGetCouponsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCouponsQuery(), ct)))
        .WithSummary("List all coupons");

        return group;
    }
}
