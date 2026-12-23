using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Catalog;

public sealed class GetProductsQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductResponse>>
{
    public async Task<PagedResult<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Products
            .AsNoTracking()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .AsQueryable();

        var canViewInactive = request.IncludeInactive && currentUser.IsInRole(UserRole.Admin, UserRole.CatalogManager);
        query = ApplyFilter(query, request, canViewInactive);
        query = ApplySorting(query, request.Sort);

        return await query.ToPagedResultAsync(request.Page, request.PageSize, p => p.ToResponse(), cancellationToken);
    }

    private static IQueryable<Product> ApplyFilter(IQueryable<Product> query, GetProductsQuery request, bool canViewInactive)
    {
        var term = request.Query?.Trim().ToLowerInvariant() ?? string.Empty;
        var slug = request.CategorySlug?.Trim().ToLowerInvariant() ?? string.Empty;

        return query
            .ApplyFilter(!canViewInactive, p => p.Status == ProductStatus.Active)
            .ApplyFilter(!string.IsNullOrEmpty(term), p =>
                p.Name.ToLower().Contains(term) ||
                p.Sku.ToLower().Contains(term) ||
                p.ShortDescription.ToLower().Contains(term) ||
                p.Brand.Name.ToLower().Contains(term) ||
                p.Category.Name.ToLower().Contains(term))
            .ApplyFilter(!string.IsNullOrEmpty(slug), p => p.Category.Slug.ToLower() == slug)
            .ApplyFilter(request.BrandIds is { Count: > 0 }, p => request.BrandIds!.Contains(p.BrandId))
            .ApplyFilter(request.MinPrice is > 0, p => p.Price >= request.MinPrice!.Value)
            .ApplyFilter(request.MaxPrice is > 0, p => p.Price <= request.MaxPrice!.Value)
            .ApplyFilter(request.MinRating is > 0, p => p.Rating >= request.MinRating!.Value)
            .ApplyFilter(request.MinDiscount is > 0, p => p.DiscountPercent >= request.MinDiscount!.Value)
            .ApplyFilter(request.InStockOnly, p => p.Stock > 0 && p.Variants.Any(v => v.Active && v.Stock > 0));
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sort) =>
        sort?.ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.Rating).ThenByDescending(p => p.ReviewCount),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.Featured).ThenByDescending(p => p.ReviewCount)
        };
}
