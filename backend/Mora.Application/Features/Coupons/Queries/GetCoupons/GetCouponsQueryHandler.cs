using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetCouponsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCouponsQuery, IReadOnlyList<CouponResponse>>
{
    public async Task<IReadOnlyList<CouponResponse>> Handle(GetCouponsQuery request, CancellationToken cancellationToken)
    {
        var items = await db.Coupons.AsNoTracking().OrderByDescending(c => c.CreatedAt).ToListAsync(cancellationToken);
        return items.Select(c => c.ToResponse()).ToList();
    }
}
