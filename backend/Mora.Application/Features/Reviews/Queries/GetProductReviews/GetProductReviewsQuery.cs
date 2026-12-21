using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Reviews;

public sealed record GetProductReviewsQuery(long ProductId) : IQuery<IReadOnlyList<ReviewResponse>>;
