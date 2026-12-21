using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetRolesEndpoint
{
    public static IEndpointRouteBuilder MapGetRolesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/roles", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetRolesQuery(), ct)))
        .WithTags("Roles")
        .WithSummary("List role definitions and user counts")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return app;
    }
}
