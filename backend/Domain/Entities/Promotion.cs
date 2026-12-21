using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class Promotion : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PromotionDiscountType DiscountType { get; set; }
    public decimal Value { get; set; }
    public string? TargetCategory { get; set; }
    public decimal? MinSpend { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public bool Active { get; set; } = true;
}
