namespace Mora.API.Endpoints;

public static class GetHealthEndpoint
{
    public static RouteGroupBuilder MapGetHealthEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", () => Results.Ok(new
        {
            status = "Healthy",
            service = "MORA.API",
            timestampUtc = DateTime.UtcNow
        }))
        .WithName("GetHealth")
        .WithSummary("Check API health status")
        .AllowAnonymous();

        return group;
    }
}
