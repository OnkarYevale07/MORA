using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class Review : BaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public bool VerifiedPurchase { get; set; }
    public int HelpfulCount { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Published;
}
