using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class ClearCartCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<ClearCartCommand>
{
    public async Task Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var items = await db.CartItems.Where(c => c.UserId == userId).ToListAsync(cancellationToken);
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync(cancellationToken);
    }
}
