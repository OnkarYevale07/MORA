using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DiscountType DiscountType { get; set; }
    public decimal Value { get; set; }
    public decimal MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime ValidFromUtc { get; set; }
    public DateTime ValidUntilUtc { get; set; }
    public int UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public bool Active { get; set; } = true;
    public Guid ConcurrencyStamp { get; set; } = Guid.NewGuid();
}
