using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.Reviews;

public sealed class UpdateReviewStatusCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateReviewStatusCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(UpdateReviewStatusCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<ReviewStatus>(request.Status, out var status))
            throw new BusinessRuleException($"Invalid review status '{request.Status}'.");

        var review = await db.Reviews.GetByIdAsync(request.ReviewId, cancellationToken);
        review.Status = status;
        await db.SaveChangesAsync(cancellationToken);
        return review.ToResponse();
    }
}
