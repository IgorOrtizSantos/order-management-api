namespace OrderManagement.Application.Orders.DTOs.Requests;

public sealed record CreateOrderRequest(Guid CustomerId, IReadOnlyList<CreateOrderItemRequest> Items);
