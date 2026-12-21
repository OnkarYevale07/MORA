using Mora.Domain.Common;

namespace Mora.Domain.Entities;

public class HomepageContent : BaseEntity
{
    public string AnnouncementText { get; set; } = string.Empty;
    public bool AnnouncementEnabled { get; set; } = true;
    public string HeroEyebrow { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroSubtitle { get; set; } = string.Empty;
    public string HeroCtaLabel { get; set; } = string.Empty;
    public string HeroCtaLink { get; set; } = string.Empty;
    public string HeroImageUrl { get; set; } = string.Empty;
    public string EditorialTitle { get; set; } = string.Empty;
    public string EditorialBody { get; set; } = string.Empty;
}
