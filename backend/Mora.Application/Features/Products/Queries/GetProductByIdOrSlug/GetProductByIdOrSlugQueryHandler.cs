using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Catalog;

public sealed class GetProductByIdOrSlugQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductByIdOrSlugQuery, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductByIdOrSlugQuery request, CancellationToken cancellationToken)
    {
        var isId = long.TryParse(request.IdOrSlug, out var id);
        var product = await db.Products
            .AsNoTracking()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .GetSingleAsync(p => isId ? p.Id == id : p.Slug == request.IdOrSlug, request.IdOrSlug, cancellationToken);

        return product.ToResponse();
    }
}
