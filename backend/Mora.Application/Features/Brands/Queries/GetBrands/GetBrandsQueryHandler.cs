using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Catalog;

public sealed class GetBrandsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetBrandsQuery, IReadOnlyList<BrandResponse>>
{
    public async Task<IReadOnlyList<BrandResponse>> Handle(GetBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = await db.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync(cancellationToken);
        return brands.Select(b => b.ToResponse()).ToList();
    }
}
