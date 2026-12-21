using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class Product : BaseEntity
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long BrandId { get; set; }
    public Brand Brand { get; set; } = null!;
    public long CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int? DiscountPercent { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public List<string> Images { get; set; } = [];
    public string Sku { get; set; } = string.Empty;
    public int Stock { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Active;
    public bool Featured { get; set; }
    public bool IsBestSeller { get; set; }
    public bool IsNewArrival { get; set; }
    public List<string> Tags { get; set; } = [];
    public List<ProductSpecification> Specifications { get; set; } = [];
    public string? CareInstructions { get; set; }
    public string? Warranty { get; set; }
    public string DeliveryEstimate { get; set; } = "3–5 business days";
    public int ReturnWindowDays { get; set; } = 15;
    public decimal TaxRatePercent { get; set; } = 18;
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }

    public ICollection<ProductVariant> Variants { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];

    public void RecalculateStock()
    {
        Stock = Variants.Where(v => v.Active).Sum(v => v.Stock);
    }
}
