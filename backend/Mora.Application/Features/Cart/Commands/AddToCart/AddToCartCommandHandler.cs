using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class AddToCartCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<AddToCartCommand, CartResponse>
{
    public async Task<CartResponse> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var variant = await db.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == request.VariantId && v.ProductId == request.ProductId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductVariant), request.VariantId);

        if (!variant.Active || variant.Stock <= 0)
            throw new BusinessRuleException("This variant is currently out of stock.");

        var existing = await db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == request.ProductId && c.VariantId == request.VariantId, cancellationToken);

        if (existing is not null)
        {
            existing.Quantity = Math.Min(existing.Quantity + request.Quantity, variant.Stock);
        }
        else
        {
            db.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                VariantId = request.VariantId,
                Quantity = Math.Min(request.Quantity, variant.Stock)
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return await CartBuilder.BuildForUserAsync(db, userId, null, cancellationToken);
    }
}
