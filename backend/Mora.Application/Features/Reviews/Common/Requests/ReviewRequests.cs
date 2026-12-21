namespace Mora.Application.Features.Reviews;

public sealed record CreateReviewRequest(int Rating, string Title, string Comment);
public sealed record UpdateReviewStatusRequest(string Status);
