using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class UpdateHomepageContentEndpoint
{
    public static IEndpointRouteBuilder MapUpdateHomepageContentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/homepage", async (UpdateHomepageContentRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(), ct)))
        .WithTags("Homepage")
        .WithSummary("Update storefront homepage content")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return app;
    }
}
