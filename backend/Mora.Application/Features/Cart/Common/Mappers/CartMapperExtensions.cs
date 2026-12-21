using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.CartAndWishlist;

public static class CartMapperExtensions
{
    public static CartItemResponse ToResponse(this CartItem c) => new(
        c.Id,
        c.ProductId,
        c.VariantId,
        c.Variant.Sku,
        c.Product.Name,
        c.Product.Brand.Name,
        c.Variant.Name,
        c.Variant.ImageUrl ?? c.Product.Images.FirstOrDefault() ?? string.Empty,
        c.Variant.Price,
        c.Variant.OriginalPrice,
        c.Quantity,
        c.Variant.Stock,
        c.Product.TaxRatePercent);

    public static AddToCartCommand ToCreate(this AddToCartRequest req) =>
        new(req.ProductId, req.VariantId, req.Quantity);

    public static UpdateCartItemCommand ToUpdate(this UpdateCartItemRequest req, long itemId) =>
        new(itemId, req.Quantity);

    public static ValidateCouponCommand ToCommand(this ValidateCouponRequest req) =>
        new(req.Code, req.Subtotal);
}

internal static class CartBuilder
{
    private const decimal FreeShippingThreshold = 1999m;
    private const decimal StandardShippingFee = 99m;

    public static async Task<CartResponse> BuildForUserAsync(
        IApplicationDbContext db,
        long userId,
        string? couponCode,
        CancellationToken cancellationToken)
    {
        var rows = await db.CartItems.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Include(c => c.Product).ThenInclude(p => p.Brand)
            .Include(c => c.Variant)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        var items = rows.Select(c => c.ToResponse()).ToList();

        var itemCount = items.Sum(i => i.Quantity);
        var subtotal = items.Sum(i => i.UnitPrice * i.Quantity);
        var productSavings = items.Sum(i =>
            i.OriginalPrice.HasValue && i.OriginalPrice.Value > i.UnitPrice
                ? (i.OriginalPrice.Value - i.UnitPrice) * i.Quantity
                : 0m);

        decimal couponDiscount = 0m;
        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var code = couponCode.Trim().ToUpperInvariant();
            var now = DateTime.UtcNow;
            var coupon = await db.Coupons.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == code && c.Active && c.ValidUntilUtc >= now, cancellationToken);

            if (coupon is not null && subtotal >= coupon.MinOrderAmount && coupon.UsedCount < coupon.UsageLimit)
            {
                if (coupon.DiscountType == DiscountType.Percentage)
                {
                    couponDiscount = Math.Round(subtotal * coupon.Value / 100m, 0, MidpointRounding.AwayFromZero);
                    if (coupon.MaxDiscountAmount.HasValue)
                        couponDiscount = Math.Min(couponDiscount, coupon.MaxDiscountAmount.Value);
                }
                else
                {
                    couponDiscount = Math.Min(coupon.Value, subtotal);
                }
            }
        }

        var discountedSubtotal = Math.Max(0m, subtotal - couponDiscount);
        var shippingFee = items.Count == 0 || discountedSubtotal >= FreeShippingThreshold ? 0m : StandardShippingFee;
        var taxAmount = items.Sum(i =>
        {
            var lineTotal = i.UnitPrice * i.Quantity;
            return Math.Round(lineTotal - lineTotal / (1m + i.TaxRatePercent / 100m), 0, MidpointRounding.AwayFromZero);
        });
        var total = discountedSubtotal + shippingFee;
        var amountToFreeShipping = Math.Max(0m, FreeShippingThreshold - discountedSubtotal);

        return new CartResponse(
            items,
            new CartSummaryResponse(
                itemCount, subtotal, productSavings, couponDiscount,
                shippingFee, taxAmount, total, FreeShippingThreshold, amountToFreeShipping));
    }
}
