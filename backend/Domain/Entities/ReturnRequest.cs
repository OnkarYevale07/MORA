using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class ReturnRequest : BaseEntity
{
    public string ReturnNumber { get; set; } = string.Empty;
    public long OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal RefundAmount { get; set; }
    public ReturnStatus Status { get; set; } = ReturnStatus.Requested;
}
