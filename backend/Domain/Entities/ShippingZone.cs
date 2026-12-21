using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class ShippingZone : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Regions { get; set; } = string.Empty;
    public decimal StandardRate { get; set; }
    public decimal ExpressRate { get; set; }
    public decimal FreeShippingThreshold { get; set; }
    public string EstimatedDays { get; set; } = string.Empty;
    public bool Active { get; set; } = true;
}
