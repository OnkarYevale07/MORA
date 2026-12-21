using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class RemoveWishlistCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<RemoveWishlistCommand>
{
    public async Task Handle(RemoveWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var existing = await db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == request.ProductId, cancellationToken);

        if (existing is not null)
        {
            db.WishlistItems.Remove(existing);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
