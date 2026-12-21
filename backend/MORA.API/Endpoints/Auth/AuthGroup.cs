namespace Mora.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/auth")
            .WithTags("Authentication")
            .MapRegisterEndpoint()
            .MapLoginEndpoint()
            .MapRefreshTokenEndpoint()
            .MapLogoutEndpoint()
            .MapForgotPasswordEndpoint()
            .MapGetCurrentUserEndpoint()
            .MapUpdateProfileEndpoint()
            .MapChangePasswordEndpoint();

        return app;
    }
}
