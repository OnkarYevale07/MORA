using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class TogglePromotionCommandHandler(IApplicationDbContext db) : IRequestHandler<TogglePromotionCommand, PromotionResponse>
{
    public async Task<PromotionResponse> Handle(TogglePromotionCommand request, CancellationToken cancellationToken)
    {
        var promo = await db.Promotions.GetByIdAsync(request.Id, cancellationToken);
        promo.Active = !promo.Active;
        await db.SaveChangesAsync(cancellationToken);
        return promo.ToResponse();
    }
}
