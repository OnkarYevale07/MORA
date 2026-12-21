using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record GetCartQuery(string? CouponCode = null) : IQuery<CartResponse>;
