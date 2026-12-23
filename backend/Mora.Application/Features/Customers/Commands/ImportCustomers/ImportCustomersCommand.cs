using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record ImportCustomerItem(
    string FullName,
    string Email,
    string Phone = "",
    string Status = "active");

public sealed record ImportCustomersCommand(IReadOnlyList<ImportCustomerItem> Customers)
    : ICommand<ImportCustomersResponse>;

public sealed record ImportCustomersResponse(
    int ImportedCount,
    int SkippedCount,
    IReadOnlyList<CustomerSummaryResponse> Customers);
