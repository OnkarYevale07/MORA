using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class RegisterEndpoint
{
    public static RouteGroupBuilder MapRegisterEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/register", async (RegisterRequest request, ISender sender, HttpContext http, CancellationToken ct) =>
        {
            var result = await sender.Send(request.ToCommand(), ct);
            AuthCookieHelper.SetAuthCookies(
                http,
                result.AccessToken,
                result.ExpiresAtUtc,
                result.RefreshToken,
                result.RefreshTokenExpiresAtUtc);
            return Results.Created("/api/v1/auth/me", result.ToAuthResponse());
        })
        .WithSummary("Register a new customer account")
        .AllowAnonymous();

        return group;
    }
}
