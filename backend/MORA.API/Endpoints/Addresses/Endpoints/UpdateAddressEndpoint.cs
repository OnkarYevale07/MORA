using MediatR;
using Mora.Application.Features.Addresses;

namespace Mora.API.Endpoints;

public static class UpdateAddressEndpoint
{
    public static RouteGroupBuilder MapUpdateAddressEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SaveAddressRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update an existing address");

        return group;
    }
}
