using Mora.Application.Common.CQRS;
using Mora.Application.Common.Models;

namespace Mora.Application.Features.Catalog;

public sealed record GetProductsQuery(
    string? Query,
    string? CategorySlug,
    List<long>? BrandIds,
    decimal? MinPrice,
    decimal? MaxPrice,
    double? MinRating,
    bool InStockOnly = false,
    bool IncludeInactive = false,
    string? Sort = "relevance",
    int Page = 1,
    int PageSize = 12,
    int? MinDiscount = null) : IQuery<PagedResult<ProductResponse>>;
