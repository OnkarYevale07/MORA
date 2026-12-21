using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class DeleteCouponEndpoint
{
    public static RouteGroupBuilder MapDeleteCouponEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{id:long}", async (long id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteCouponCommand(id), ct);
            return Results.NoContent();
        })
        .WithSummary("Delete a coupon");

        return group;
    }
}
