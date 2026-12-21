using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Catalog;

public sealed class GetProductSuggestionsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductSuggestionsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<IReadOnlyList<ProductResponse>> Handle(GetProductSuggestionsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Term))
            return [];

        var term = request.Term.Trim().ToLowerInvariant();
        var limit = Math.Clamp(request.Limit, 1, 20);

        var items = await db.Products
            .AsNoTracking()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .Where(p => p.Status == ProductStatus.Active &&
                        (p.Name.ToLower().Contains(term) ||
                         p.Sku.ToLower().Contains(term) ||
                         p.Brand.Name.ToLower().Contains(term) ||
                         p.Category.Name.ToLower().Contains(term)))
            .Take(limit)
            .ToListAsync(cancellationToken);

        return items.Select(p => p.ToResponse()).ToList();
    }
}
