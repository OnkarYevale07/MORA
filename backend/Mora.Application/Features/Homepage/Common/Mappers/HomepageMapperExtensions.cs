using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class HomepageMapperExtensions
{
    public static HomepageContentResponse ToResponse(this HomepageContent h) => new(
        h.AnnouncementText, h.AnnouncementEnabled, h.HeroEyebrow, h.HeroTitle,
        h.HeroSubtitle, h.HeroCtaLabel, h.HeroCtaLink, h.HeroImageUrl,
        h.EditorialTitle, h.EditorialBody);

    public static UpdateHomepageContentCommand ToUpdate(this UpdateHomepageContentRequest req) => new(
        req.AnnouncementText, req.AnnouncementEnabled, req.HeroEyebrow, req.HeroTitle,
        req.HeroSubtitle, req.HeroCtaLabel, req.HeroCtaLink, req.HeroImageUrl,
        req.EditorialTitle, req.EditorialBody);
}
