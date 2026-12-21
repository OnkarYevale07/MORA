using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.AdminAndStore;

public sealed class SaveCouponCommandHandler(IApplicationDbContext db) : IRequestHandler<SaveCouponCommand, CouponResponse>
{
    public async Task<CouponResponse> Handle(SaveCouponCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<DiscountType>(request.DiscountType, out var discountType))
            throw new BusinessRuleException($"Invalid discount type '{request.DiscountType}'.");

        Coupon coupon;
        if (request.Id.HasValue)
        {
            coupon = await db.Coupons.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            coupon = new Coupon();
            db.Coupons.Add(coupon);
        }

        coupon.Code = request.Code.Trim().ToUpperInvariant();
        coupon.Description = request.Description.Trim();
        coupon.DiscountType = discountType;
        coupon.Value = request.Value;
        coupon.MinOrderAmount = request.MinOrderAmount;
        coupon.MaxDiscountAmount = request.MaxDiscountAmount;
        coupon.ValidFromUtc = request.ValidFrom.ToUniversalTime();
        coupon.ValidUntilUtc = request.ValidUntil.ToUniversalTime();
        coupon.UsageLimit = request.UsageLimit;
        coupon.Active = request.Active;

        await db.SaveChangesAsync(cancellationToken);
        return coupon.ToResponse();
    }
}
