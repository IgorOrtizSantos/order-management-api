using OrderManagement.Application.Orders.DTOs.Responses;
using OrderManagement.Domain.Orders.Entities;

namespace OrderManagement.Application.Common.Mapping;

public static class OrderMappingExtensions
{
    public static OrderResponse ToResponse(this Order order)
        => new(
            order.Id,
            order.CustomerId,
            order.Status.ToString(),
            order.CreatedAt,
            order.TotalAmount,
            order.Items.Select(item => new OrderItemResponse(
                item.Id,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.Total)).ToList());
}
