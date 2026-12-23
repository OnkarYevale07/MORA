namespace Mora.API.Endpoints;

internal static class AuthCookieHelper
{
    public const string AccessCookieName = "mora_access_token";
    public const string RefreshCookieName = "mora_refresh_token";

    public static void SetAuthCookies(
        HttpContext http,
        string accessToken,
        DateTime accessExpiresAtUtc,
        string refreshToken,
        DateTime refreshExpiresAtUtc)
    {
        http.Response.Cookies.Append(AccessCookieName, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = http.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = accessExpiresAtUtc,
            Path = "/api"
        });

        http.Response.Cookies.Append(RefreshCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = http.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = refreshExpiresAtUtc,
            Path = "/api/v1/auth"
        });
    }

    public static void ClearAuthCookies(HttpContext http)
    {
        http.Response.Cookies.Delete(AccessCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = http.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api"
        });

        http.Response.Cookies.Delete(RefreshCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = http.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api/v1/auth"
        });
    }
}
