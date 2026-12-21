using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetAnalyticsEndpoint
{
    public static IEndpointRouteBuilder MapGetAnalyticsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/analytics", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetAnalyticsSummaryQuery(), ct)))
        .WithTags("Analytics")
        .WithSummary("Get store analytics KPIs")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyStaffOnly);

        return app;
    }
}
