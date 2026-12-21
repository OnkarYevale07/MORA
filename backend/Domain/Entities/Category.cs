using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public long? ParentId { get; set; }
    public Category? Parent { get; set; }
    public bool Featured { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}
