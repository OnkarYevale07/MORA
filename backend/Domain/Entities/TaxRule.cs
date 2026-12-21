using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class TaxRule : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string HsnCode { get; set; } = string.Empty;
    public decimal RatePercent { get; set; }
    public bool Inclusive { get; set; } = true;
    public bool Active { get; set; } = true;
}
