using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class RefreshTokenEndpoint
{
    public static RouteGroupBuilder MapRefreshTokenEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/refresh", async (RefreshTokenRequest? body, ISender sender, HttpContext http, CancellationToken ct) =>
        {
            var token = body?.RefreshToken ?? http.Request.Cookies[AuthCookieHelper.RefreshCookieName] ?? string.Empty;
            var result = await sender.Send(new RefreshTokenCommand(token), ct);
            AuthCookieHelper.SetAuthCookies(
                http,
                result.AccessToken,
                result.ExpiresAtUtc,
                result.RefreshToken,
                result.RefreshTokenExpiresAtUtc);
            return Results.Ok(result.ToAuthResponse());
        })
        .WithSummary("Refresh access token using HttpOnly cookie or body token")
        .AllowAnonymous();

        return group;
    }
}
