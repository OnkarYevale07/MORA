using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class ShipmentEvent : BaseEntity
{
    public long OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public OrderStatus Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
