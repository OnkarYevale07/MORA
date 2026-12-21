using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Reviews;

public sealed record UpdateReviewStatusCommand(long ReviewId, string Status) : ICommand<ReviewResponse>;
