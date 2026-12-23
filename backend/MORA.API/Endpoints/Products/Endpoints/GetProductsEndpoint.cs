using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetProductsEndpoint
{
    public static RouteGroupBuilder MapGetProductsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            string? query,
            string? categorySlug,
            long[]? brandIds,
            decimal? minPrice,
            decimal? maxPrice,
            double? minRating,
            bool inStockOnly = false,
            bool includeInactive = false,
            string? sort = "relevance",
            int page = 1,
            int pageSize = 12,
            int? minDiscount = null,
            ISender sender = null!,
            CancellationToken ct = default) =>
        {
            var result = await sender.Send(new GetProductsQuery(
                query, categorySlug, brandIds?.ToList(), minPrice, maxPrice, minRating,
                inStockOnly, includeInactive, sort, page, pageSize, minDiscount), ct);
            return Results.Ok(result);
        })
        .WithSummary("Search and filter products with pagination")
        .AllowAnonymous();

        return group;
    }
}
