using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Features.Catalog;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class GetWishlistQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetWishlistQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<IReadOnlyList<ProductResponse>> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var items = await db.WishlistItems.AsNoTracking()
            .Where(w => w.UserId == userId)
            .Include(w => w.Product).ThenInclude(p => p.Brand)
            .Include(w => w.Product).ThenInclude(p => p.Category)
            .Include(w => w.Product).ThenInclude(p => p.Variants)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(w => w.Product.ToResponse()).ToList();
    }
}
