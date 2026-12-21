using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class UpdateProfileEndpoint
{
    public static RouteGroupBuilder MapUpdateProfileEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/me", async (UpdateProfileRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(), ct)))
        .WithSummary("Update current user profile")
        .RequireAuthorization();

        return group;
    }
}
