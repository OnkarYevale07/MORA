using MediatR;
using Mora.Application.Features.Addresses;

namespace Mora.API.Endpoints;

public static class DeleteAddressEndpoint
{
    public static RouteGroupBuilder MapDeleteAddressEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{id:long}", async (long id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteAddressCommand(id), ct);
            return Results.NoContent();
        })
        .WithSummary("Delete an address");

        return group;
    }
}
