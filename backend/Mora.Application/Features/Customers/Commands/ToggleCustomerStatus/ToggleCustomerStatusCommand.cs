using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record ToggleCustomerStatusCommand(long CustomerId) : ICommand<CustomerSummaryResponse>;
