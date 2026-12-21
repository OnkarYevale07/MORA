using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class AdjustVariantStockEndpoint
{
    public static RouteGroupBuilder MapAdjustVariantStockEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/{id:long}/variants/{variantId:long}/stock", async (
            long id, long variantId, AdjustVariantStockRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToCommand(id, variantId), ct)))
        .WithSummary("Adjust variant inventory stock and log audit entry")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
