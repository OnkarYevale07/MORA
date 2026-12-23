using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;

namespace Mora.Application.Features.CartAndWishlist;

public sealed class ValidateCouponCommandHandler(IApplicationDbContext db)
    : IRequestHandler<ValidateCouponCommand, CouponValidationResponse>
{
    public async Task<CouponValidationResponse> Handle(ValidateCouponCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code))
            return new CouponValidationResponse(false, "Please enter a coupon code.", null, 0);

        var coupon = await db.Coupons.AsNoTracking().FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        if (coupon is null)
            return new CouponValidationResponse(false, $"Coupon '{code}' was not found.", null, 0);

        var now = DateTime.UtcNow;
        if (!coupon.Active || coupon.ValidUntilUtc < now || coupon.ValidFromUtc > now || coupon.UsedCount >= coupon.UsageLimit)
            return new CouponValidationResponse(false, $"Coupon '{code}' has expired or is inactive.", null, 0);

        if (request.Subtotal < coupon.MinOrderAmount)
            return new CouponValidationResponse(false, $"Minimum order of ₹{coupon.MinOrderAmount:N0} required for {code}.", null, 0);

        var discount = coupon.DiscountType == DiscountType.Percentage
            ? Math.Round(request.Subtotal * coupon.Value / 100m, 0, MidpointRounding.AwayFromZero)
            : Math.Min(coupon.Value, request.Subtotal);

        if (coupon.MaxDiscountAmount.HasValue)
            discount = Math.Min(discount, coupon.MaxDiscountAmount.Value);

        return new CouponValidationResponse(
            true,
            $"Applied {coupon.Code}",
            coupon.Code,
            discount,
            coupon.DiscountType.ToApiString(),
            coupon.Value,
            coupon.MinOrderAmount,
            coupon.MaxDiscountAmount);
    }
}
