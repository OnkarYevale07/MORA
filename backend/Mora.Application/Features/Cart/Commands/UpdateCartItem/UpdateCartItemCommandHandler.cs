using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class UpdateCartItemCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<UpdateCartItemCommand, CartResponse>
{
    public async Task<CartResponse> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var item = await db.CartItems
            .Include(c => c.Variant)
            .FirstOrDefaultAsync(c => c.Id == request.ItemId && c.UserId == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(CartItem), request.ItemId);

        if (request.Quantity <= 0)
            db.CartItems.Remove(item);
        else
            item.Quantity = Math.Min(request.Quantity, Math.Max(1, item.Variant.Stock));

        await db.SaveChangesAsync(cancellationToken);
        return await CartBuilder.BuildForUserAsync(db, userId, null, cancellationToken);
    }
}
