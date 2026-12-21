using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Catalog;

public sealed class GetCategoryBySlugQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCategoryBySlugQuery, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(GetCategoryBySlugQuery request, CancellationToken cancellationToken)
    {
        var category = await db.Categories.AsNoTracking()
            .GetSingleAsync(c => c.Slug == request.Slug, request.Slug, cancellationToken);

        var count = await db.Products.CountAsync(
            p => p.CategoryId == category.Id && p.Status == ProductStatus.Active,
            cancellationToken);

        return category.ToResponse(count);
    }
}
