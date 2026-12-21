using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public sealed class SaveTaxRuleCommandHandler(IApplicationDbContext db) : IRequestHandler<SaveTaxRuleCommand, TaxRuleResponse>
{
    public async Task<TaxRuleResponse> Handle(SaveTaxRuleCommand request, CancellationToken cancellationToken)
    {
        TaxRule rule;
        if (request.Id.HasValue)
        {
            rule = await db.TaxRules.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            rule = new TaxRule();
            db.TaxRules.Add(rule);
        }

        rule.Name = request.Name.Trim();
        rule.Category = request.Category.Trim();
        rule.HsnCode = request.HsnCode.Trim();
        rule.RatePercent = request.RatePercent;
        rule.Inclusive = request.Inclusive;
        rule.Active = request.Active;

        await db.SaveChangesAsync(cancellationToken);
        return rule.ToResponse();
    }
}
