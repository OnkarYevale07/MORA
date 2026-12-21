using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Reviews;

public sealed class MarkReviewHelpfulCommandHandler(IApplicationDbContext db)
    : IRequestHandler<MarkReviewHelpfulCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(MarkReviewHelpfulCommand request, CancellationToken cancellationToken)
    {
        var review = await db.Reviews.GetByIdAsync(request.ReviewId, cancellationToken);
        review.HelpfulCount += 1;
        await db.SaveChangesAsync(cancellationToken);
        return review.ToResponse();
    }
}
