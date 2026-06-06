namespace OrderManagement.Application.Orders.DTOs.Responses;

public sealed record OrderItemResponse(Guid Id, string ProductName, int Quantity, decimal UnitPrice, decimal Total);
