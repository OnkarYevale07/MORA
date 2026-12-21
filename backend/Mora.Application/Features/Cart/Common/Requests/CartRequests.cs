namespace Mora.Application.Features.CartAndWishlist;

public sealed record AddToCartRequest(long ProductId, long VariantId, int Quantity = 1);
public sealed record UpdateCartItemRequest(int Quantity);
public sealed record ValidateCouponRequest(string Code, decimal Subtotal);
