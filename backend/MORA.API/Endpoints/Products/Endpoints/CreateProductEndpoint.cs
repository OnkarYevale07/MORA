using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class CreateProductEndpoint
{
    public static RouteGroupBuilder MapCreateProductEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveProductRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/products/{created.Id}", created);
        })
        .WithSummary("Create a product")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
