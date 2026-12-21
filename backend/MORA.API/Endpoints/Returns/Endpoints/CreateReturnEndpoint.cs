using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class CreateReturnEndpoint
{
    public static RouteGroupBuilder MapCreateReturnEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (CreateReturnRequestModel request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/returns/{created.Id}", created);
        })
        .WithSummary("Submit a return request");

        return group;
    }
}
