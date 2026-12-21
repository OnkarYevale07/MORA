using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public static class CustomerMapperExtensions
{
    public static CustomerSummaryResponse ToCustomerSummaryResponse(this User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Phone,
        user.Status.ToApiString(),
        user.Orders.Count,
        user.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total),
        user.Orders.OrderByDescending(o => o.CreatedAt).Select(o => (DateTime?)o.CreatedAt).FirstOrDefault(),
        user.CreatedAt);
}
