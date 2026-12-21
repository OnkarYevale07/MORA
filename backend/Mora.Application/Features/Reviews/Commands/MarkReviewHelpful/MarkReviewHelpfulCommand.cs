using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Reviews;

public sealed record MarkReviewHelpfulCommand(long ReviewId) : ICommand<ReviewResponse>;
