using MediatR;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class GetCartQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetCartQuery, CartResponse>
{
    public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        return await CartBuilder.BuildForUserAsync(db, userId, request.CouponCode, cancellationToken);
    }
}
