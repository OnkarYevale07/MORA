using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class CouponMapperExtensions
{
    public static CouponResponse ToResponse(this Coupon c) => new(
        c.Id, c.Code, c.Description, c.DiscountType.ToApiString(), c.Value,
        c.MinOrderAmount, c.MaxDiscountAmount, c.ValidFromUtc, c.ValidUntilUtc,
        c.UsageLimit, c.UsedCount, c.Active);

    public static SaveCouponCommand ToCreate(this SaveCouponRequest req) => new(
        null, req.Code, req.Description, req.DiscountType, req.Value, req.MinOrderAmount,
        req.MaxDiscountAmount, req.ValidFrom, req.ValidUntil, req.UsageLimit, req.Active);

    public static SaveCouponCommand ToUpdate(this SaveCouponRequest req, long id) => new(
        id, req.Code, req.Description, req.DiscountType, req.Value, req.MinOrderAmount,
        req.MaxDiscountAmount, req.ValidFrom, req.ValidUntil, req.UsageLimit, req.Active);
}
