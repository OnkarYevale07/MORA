namespace Mora.API.Endpoints;

internal static class AuthCookieHelper
{
    public const string RefreshCookieName = "mora_refresh_token";

    public static void SetRefreshCookie(HttpContext http, string token, DateTime expiresAtUtc)
    {
        http.Response.Cookies.Append(RefreshCookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = http.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = expiresAtUtc,
            Path = "/api/v1/auth"
        });
    }
}
