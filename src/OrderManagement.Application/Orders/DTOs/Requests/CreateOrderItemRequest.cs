namespace OrderManagement.Application.Orders.DTOs.Requests;

public sealed record CreateOrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);
