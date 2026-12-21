using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Reviews;

public sealed record CreateReviewCommand(
    long ProductId, 
    int Rating, 
    string Title, 
    string Comment
    ) : ICommand<ReviewResponse>;
