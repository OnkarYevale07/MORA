namespace Mora.Application.Features.AdminAndStore;

public sealed record HomepageContentResponse(
    string AnnouncementText,
    bool AnnouncementEnabled,
    string HeroEyebrow,
    string HeroTitle,
    string HeroSubtitle,
    string HeroCtaLabel,
    string HeroCtaLink,
    string HeroImageUrl,
    string EditorialTitle,
    string EditorialBody);
