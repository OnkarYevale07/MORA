using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class UpdateCategoryEndpoint
{
    public static RouteGroupBuilder MapUpdateCategoryEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SaveCategoryRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update a category")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
