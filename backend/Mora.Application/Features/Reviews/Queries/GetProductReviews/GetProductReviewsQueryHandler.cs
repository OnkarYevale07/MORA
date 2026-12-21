using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Reviews;

public sealed class GetProductReviewsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductReviewsQuery, IReadOnlyList<ReviewResponse>>
{
    public async Task<IReadOnlyList<ReviewResponse>> Handle(GetProductReviewsQuery request, CancellationToken cancellationToken)
    {
        var items = await db.Reviews.AsNoTracking()
            .Where(r => r.ProductId == request.ProductId && r.Status == ReviewStatus.Published)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(r => r.ToResponse()).ToList();
    }
}
