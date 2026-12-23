using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ColorName { get; set; }
    public string? ColorHex { get; set; }
    public string? Size { get; set; }
    public string? Capacity { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? ImageUrl { get; set; }
    public List<string> Images { get; set; } = [];
    public int Stock { get; set; }
    public int LowStockThreshold { get; set; } = 5;
    public bool Active { get; set; } = true;
    public Guid ConcurrencyStamp { get; set; } = Guid.NewGuid();
}
