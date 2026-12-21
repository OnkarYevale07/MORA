using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public sealed class UpdateHomepageContentCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateHomepageContentCommand, HomepageContentResponse>
{
    public async Task<HomepageContentResponse> Handle(UpdateHomepageContentCommand request, CancellationToken cancellationToken)
    {
        var content = await db.HomepageContents.FirstOrDefaultAsync(cancellationToken);
        if (content is null)
        {
            content = new HomepageContent();
            db.HomepageContents.Add(content);
        }

        content.AnnouncementText = request.AnnouncementText;
        content.AnnouncementEnabled = request.AnnouncementEnabled;
        content.HeroEyebrow = request.HeroEyebrow;
        content.HeroTitle = request.HeroTitle;
        content.HeroSubtitle = request.HeroSubtitle;
        content.HeroCtaLabel = request.HeroCtaLabel;
        content.HeroCtaLink = request.HeroCtaLink;
        content.HeroImageUrl = request.HeroImageUrl;
        content.EditorialTitle = request.EditorialTitle;
        content.EditorialBody = request.EditorialBody;

        await db.SaveChangesAsync(cancellationToken);
        return content.ToResponse();
    }
}
