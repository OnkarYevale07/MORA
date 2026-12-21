using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class ForgotPasswordEndpoint
{
    public static RouteGroupBuilder MapForgotPasswordEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/forgot-password", async (ForgotPasswordRequest request, ISender sender, CancellationToken ct) =>
        {
            var message = await sender.Send(request.ToCommand(), ct);
            return Results.Ok(new { message });
        })
        .WithSummary("Request password reset instructions")
        .AllowAnonymous();

        return group;
    }
}
