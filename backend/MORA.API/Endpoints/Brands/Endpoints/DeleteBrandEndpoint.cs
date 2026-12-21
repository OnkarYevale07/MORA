using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class DeleteBrandEndpoint
{
    public static RouteGroupBuilder MapDeleteBrandEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{id:long}", async (long id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteBrandCommand(id), ct);
            return Results.NoContent();
        })
        .WithSummary("Delete a brand")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
