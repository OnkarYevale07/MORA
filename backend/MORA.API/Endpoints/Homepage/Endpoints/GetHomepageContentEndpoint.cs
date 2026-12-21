using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetHomepageContentEndpoint
{
    public static IEndpointRouteBuilder MapGetHomepageContentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/homepage", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetHomepageContentQuery(), ct)))
        .WithTags("Homepage")
        .WithSummary("Get storefront homepage content")
        .AllowAnonymous();

        return app;
    }
}
