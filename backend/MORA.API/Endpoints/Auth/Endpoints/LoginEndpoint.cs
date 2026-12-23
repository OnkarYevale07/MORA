using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class LoginEndpoint
{
    public static RouteGroupBuilder MapLoginEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/login", async (LoginRequest request, ISender sender, HttpContext http, CancellationToken ct) =>
        {
            var result = await sender.Send(request.ToCommand(), ct);
            AuthCookieHelper.SetAuthCookies(
                http,
                result.AccessToken,
                result.ExpiresAtUtc,
                result.RefreshToken,
                result.RefreshTokenExpiresAtUtc);
            return Results.Ok(result.ToAuthResponse());
        })
        .WithSummary("Sign in with email and password")
        .AllowAnonymous();

        return group;
    }
}
