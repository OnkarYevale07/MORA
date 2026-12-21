using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class ChangePasswordEndpoint
{
    public static RouteGroupBuilder MapChangePasswordEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/change-password", async (ChangePasswordRequest request, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(request.ToCommand(), ct);
            return Results.NoContent();
        })
        .WithSummary("Change current user password")
        .RequireAuthorization();

        return group;
    }
}
