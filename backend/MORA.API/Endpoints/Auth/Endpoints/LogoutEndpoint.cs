using MediatR;
using Mora.Application.Features.Auth;

namespace Mora.API.Endpoints;

public static class LogoutEndpoint
{
    public static RouteGroupBuilder MapLogoutEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/logout", async (RefreshTokenRequest? body, ISender sender, HttpContext http, CancellationToken ct) =>
        {
            var token = body?.RefreshToken ?? http.Request.Cookies[AuthCookieHelper.RefreshCookieName];
            await sender.Send(new LogoutCommand(token), ct);
            http.Response.Cookies.Delete(AuthCookieHelper.RefreshCookieName);
            return Results.NoContent();
        })
        .WithSummary("Sign out and revoke refresh token")
        .AllowAnonymous();

        return group;
    }
}
