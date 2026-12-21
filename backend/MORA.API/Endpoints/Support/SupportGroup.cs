namespace Mora.API.Endpoints;

public static class SupportEndpoints
{
    public static IEndpointRouteBuilder MapSupportEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/support")
            .WithTags("Support")
            .MapCreateSupportTicketEndpoint()
            .MapGetSupportTicketsEndpoint()
            .MapUpdateSupportTicketStatusEndpoint();

        return app;
    }
}
