using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class CreateCouponEndpoint
{
    public static RouteGroupBuilder MapCreateCouponEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveCouponRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/coupons/{created.Id}", created);
        })
        .WithSummary("Create a coupon");

        return group;
    }
}
