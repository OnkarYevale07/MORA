using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetInventoryAdjustmentsEndpoint
{
    public static IEndpointRouteBuilder MapGetInventoryAdjustmentsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/inventory/adjustments", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetInventoryAdjustmentsQuery(), ct)))
        .WithTags("Products")
        .WithSummary("List recent inventory stock adjustments")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return app;
    }
}
