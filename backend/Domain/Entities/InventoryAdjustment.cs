using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class InventoryAdjustment : BaseEntity
{
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public long VariantId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public int PreviousStock { get; set; }
    public int Change { get; set; }
    public int NewStock { get; set; }
    public InventoryReason Reason { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
}
