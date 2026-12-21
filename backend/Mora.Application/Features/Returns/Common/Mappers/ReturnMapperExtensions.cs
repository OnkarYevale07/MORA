using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.OrdersAndReturns;

public static class ReturnMapperExtensions
{
    public static ReturnRequestResponse ToResponse(this ReturnRequest r) => new(
        r.Id, r.ReturnNumber, r.OrderNumber, r.CustomerId, r.CustomerName,
        r.ItemName, r.Sku, r.Quantity, r.Reason, r.Notes, r.RefundAmount,
        r.Status.ToApiString(), r.CreatedAt, r.UpdatedAt ?? r.CreatedAt);

    public static CreateReturnRequestCommand ToCreate(this CreateReturnRequestModel req) =>
        new(req.OrderNumber, req.ItemName, req.Sku, req.Quantity, req.Reason, req.Notes, req.RefundAmount);

    public static UpdateReturnStatusCommand ToUpdate(this UpdateReturnStatusRequest req, long returnId) =>
        new(returnId, req.Status);
}
