using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class GetCurrentUserEndpoint
{
    public static RouteGroupBuilder MapGetCurrentUserEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/me", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCurrentUserQuery(), ct)))
        .WithSummary("Get current authenticated user profile")
        .RequireAuthorization();

        return group;
    }
}
