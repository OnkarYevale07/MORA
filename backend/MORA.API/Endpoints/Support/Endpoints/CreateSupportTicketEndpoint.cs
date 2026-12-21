using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class CreateSupportTicketEndpoint
{
    public static RouteGroupBuilder MapCreateSupportTicketEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/tickets", async (CreateSupportTicketRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/support/tickets/{created.Id}", created);
        })
        .WithSummary("Submit a support ticket")
        .AllowAnonymous();

        return group;
    }
}
