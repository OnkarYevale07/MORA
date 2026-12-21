using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public bool Active { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}
