using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class UpdateOrderStatusEndpoint
{
    public static RouteGroupBuilder MapUpdateOrderStatusEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{orderNumber}/status", async (
            string orderNumber, UpdateOrderStatusRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(orderNumber), ct)))
        .WithSummary("Update order status and append shipment timeline event")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
