using MediatR;
using Mora.Application.Features.Addresses;

namespace Mora.API.Endpoints;

public static class SetDefaultAddressEndpoint
{
    public static RouteGroupBuilder MapSetDefaultAddressEndpoint(this RouteGroupBuilder group)
    {
        group.MapPatch("/{id:long}/default", async (long id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new SetDefaultAddressCommand(id), ct);
            return Results.NoContent();
        })
        .WithSummary("Set an address as default");

        return group;
    }
}
