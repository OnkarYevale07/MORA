using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class CartItem : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public long VariantId { get; set; }
    public ProductVariant Variant { get; set; } = null!;
    public int Quantity { get; set; }
}
