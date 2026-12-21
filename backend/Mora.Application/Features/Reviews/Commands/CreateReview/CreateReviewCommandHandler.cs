using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Reviews;

public sealed class CreateReviewCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<CreateReviewCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var user = await db.Users.AsNoTracking().GetByIdAsync(userId, cancellationToken);
        var product = await db.Products.GetByIdAsync(request.ProductId, cancellationToken);

        var verifiedPurchase = await db.Orders
            .AnyAsync(o => o.CustomerId == userId && o.Items.Any(i => i.ProductId == product.Id), cancellationToken);

        var review = new Review
        {
            ProductId = product.Id,
            ProductName = product.Name,
            CustomerId = user.Id,
            CustomerName = user.FullName,
            Rating = request.Rating,
            Title = request.Title.Trim(),
            Comment = request.Comment.Trim(),
            VerifiedPurchase = verifiedPurchase,
            HelpfulCount = 0,
            Status = ReviewStatus.Published
        };

        db.Reviews.Add(review);

        var newCount = product.ReviewCount + 1;
        product.Rating = Math.Round((product.Rating * product.ReviewCount + request.Rating) / newCount, 1);
        product.ReviewCount = newCount;

        await db.SaveChangesAsync(cancellationToken);
        return review.ToResponse();
    }
}
