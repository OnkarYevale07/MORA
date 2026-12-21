using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetHomepageContentQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetHomepageContentQuery, HomepageContentResponse>
{
    public async Task<HomepageContentResponse> Handle(GetHomepageContentQuery request, CancellationToken cancellationToken)
    {
        var content = await db.HomepageContents.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return content is null
            ? new HomepageContentResponse(string.Empty, false, string.Empty, string.Empty, string.Empty, string.Empty, "/catalog", string.Empty, string.Empty, string.Empty)
            : content.ToResponse();
    }
}
