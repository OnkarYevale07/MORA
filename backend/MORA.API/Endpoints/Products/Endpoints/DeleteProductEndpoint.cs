using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class DeleteProductEndpoint
{
    public static RouteGroupBuilder MapDeleteProductEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{id:long}", async (long id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteProductCommand(id), ct);
            return Results.NoContent();
        })
        .WithSummary("Delete a product")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
