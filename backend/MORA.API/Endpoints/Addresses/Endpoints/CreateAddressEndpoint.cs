using MediatR;
using Mora.Application.Features.Addresses;

namespace Mora.API.Endpoints;

public static class CreateAddressEndpoint
{
    public static RouteGroupBuilder MapCreateAddressEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveAddressRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/addresses/{created.Id}", created);
        })
        .WithSummary("Create a new address");

        return group;
    }
}
