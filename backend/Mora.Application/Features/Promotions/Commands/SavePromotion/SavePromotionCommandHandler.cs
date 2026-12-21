using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.AdminAndStore;

public sealed class SavePromotionCommandHandler(IApplicationDbContext db) : IRequestHandler<SavePromotionCommand, PromotionResponse>
{
    public async Task<PromotionResponse> Handle(SavePromotionCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<PromotionDiscountType>(request.DiscountType, out var discountType))
            throw new BusinessRuleException($"Invalid promotion discount type '{request.DiscountType}'.");

        Promotion promo;
        if (request.Id.HasValue)
        {
            promo = await db.Promotions.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            promo = new Promotion();
            db.Promotions.Add(promo);
        }

        promo.Name = request.Name.Trim();
        promo.Description = request.Description.Trim();
        promo.DiscountType = discountType;
        promo.Value = request.Value;
        promo.TargetCategory = request.TargetCategory;
        promo.MinSpend = request.MinSpend;
        promo.StartsAtUtc = request.StartsAt.ToUniversalTime();
        promo.EndsAtUtc = request.EndsAt.ToUniversalTime();
        promo.Active = request.Active;

        await db.SaveChangesAsync(cancellationToken);
        return promo.ToResponse();
    }
}
