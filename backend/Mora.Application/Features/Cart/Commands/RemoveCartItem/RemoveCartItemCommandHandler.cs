using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class RemoveCartItemCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<RemoveCartItemCommand, CartResponse>
{
    public async Task<CartResponse> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var item = await db.CartItems
            .FirstOrDefaultAsync(c => c.Id == request.ItemId && c.UserId == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(CartItem), request.ItemId);

        db.CartItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return await CartBuilder.BuildForUserAsync(db, userId, null, cancellationToken);
    }
}
