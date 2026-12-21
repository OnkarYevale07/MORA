namespace Mora.Domain.Common;

/// <summary>
/// Base entity with auto-incrementing long identity and UTC audit metadata.
/// </summary>
public abstract class BaseEntity
{
    public long Id { get; protected set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public long? UpdatedById { get; set; }
}
