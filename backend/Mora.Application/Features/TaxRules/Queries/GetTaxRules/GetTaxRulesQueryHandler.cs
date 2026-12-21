using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetTaxRulesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetTaxRulesQuery, IReadOnlyList<TaxRuleResponse>>
{
    public async Task<IReadOnlyList<TaxRuleResponse>> Handle(GetTaxRulesQuery request, CancellationToken cancellationToken)
    {
        var items = await db.TaxRules.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken);
        return items.Select(t => t.ToResponse()).ToList();
    }
}
