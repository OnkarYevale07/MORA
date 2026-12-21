using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Reviews;

public sealed class GetAllReviewsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetAllReviewsQuery, IReadOnlyList<ReviewResponse>>
{
    public async Task<IReadOnlyList<ReviewResponse>> Handle(GetAllReviewsQuery request, CancellationToken cancellationToken)
    {
        var items = await db.Reviews.AsNoTracking().OrderByDescending(r => r.CreatedAt).ToListAsync(cancellationToken);
        return items.Select(r => r.ToResponse()).ToList();
    }
}
