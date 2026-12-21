using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class TaxRuleMapperExtensions
{
    public static TaxRuleResponse ToResponse(this TaxRule t) => new(
        t.Id, t.Name, t.Category, t.HsnCode, t.RatePercent, t.Inclusive, t.Active);

    public static SaveTaxRuleCommand ToCreate(this SaveTaxRuleRequest req) => new(
        null, req.Name, req.Category, req.HsnCode, req.RatePercent, req.Inclusive, req.Active);

    public static SaveTaxRuleCommand ToUpdate(this SaveTaxRuleRequest req, long id) => new(
        id, req.Name, req.Category, req.HsnCode, req.RatePercent, req.Inclusive, req.Active);
}
