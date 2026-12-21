using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class ToggleWishlistCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<ToggleWishlistCommand, bool>
{
    public async Task<bool> Handle(ToggleWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var existing = await db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == request.ProductId, cancellationToken);

        if (existing is not null)
        {
            db.WishlistItems.Remove(existing);
            await db.SaveChangesAsync(cancellationToken);
            return false;
        }

        if (!await db.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken))
            throw new NotFoundException(nameof(Product), request.ProductId);

        db.WishlistItems.Add(new WishlistItem { UserId = userId, ProductId = request.ProductId });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
