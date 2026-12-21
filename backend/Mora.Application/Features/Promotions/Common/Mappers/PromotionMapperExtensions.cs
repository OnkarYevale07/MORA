using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class PromotionMapperExtensions
{
    public static PromotionResponse ToResponse(this Promotion p) => new(
        p.Id, p.Name, p.Description, p.DiscountType.ToApiString(), p.Value,
        p.TargetCategory, p.MinSpend, p.StartsAtUtc, p.EndsAtUtc, p.Active);

    public static SavePromotionCommand ToCreate(this SavePromotionRequest req) => new(
        null, req.Name, req.Description, req.DiscountType, req.Value,
        req.TargetCategory, req.MinSpend, req.StartsAt, req.EndsAt, req.Active);

    public static SavePromotionCommand ToUpdate(this SavePromotionRequest req, long id) => new(
        id, req.Name, req.Description, req.DiscountType, req.Value,
        req.TargetCategory, req.MinSpend, req.StartsAt, req.EndsAt, req.Active);
}
