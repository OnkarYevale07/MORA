using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record UpdateHomepageContentCommand(
    string AnnouncementText,
    bool AnnouncementEnabled,
    string HeroEyebrow,
    string HeroTitle,
    string HeroSubtitle,
    string HeroCtaLabel,
    string HeroCtaLink,
    string HeroImageUrl,
    string EditorialTitle,
    string EditorialBody) : ICommand<HomepageContentResponse>;
