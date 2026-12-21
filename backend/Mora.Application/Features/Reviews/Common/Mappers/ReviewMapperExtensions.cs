using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Reviews;

public static class ReviewMapperExtensions
{
    public static ReviewResponse ToResponse(this Review r) => new(
        r.Id, r.ProductId, r.ProductName, r.CustomerId, r.CustomerName,
        r.Rating, r.Title, r.Comment, r.VerifiedPurchase, r.HelpfulCount,
        r.Status.ToApiString(), r.CreatedAt);

    public static CreateReviewCommand ToCreate(this CreateReviewRequest req, long productId) =>
        new(productId, req.Rating, req.Title, req.Comment);

    public static UpdateReviewStatusCommand ToUpdate(this UpdateReviewStatusRequest req, long reviewId) =>
        new(reviewId, req.Status);
}
