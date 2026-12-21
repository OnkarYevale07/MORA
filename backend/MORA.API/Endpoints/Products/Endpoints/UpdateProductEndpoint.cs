using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class UpdateProductEndpoint
{
    public static RouteGroupBuilder MapUpdateProductEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SaveProductRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update a product")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
