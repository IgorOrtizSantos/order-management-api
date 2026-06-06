using MediatR;
using OrderManagement.Application.Orders.DTOs.Requests;
using OrderManagement.Application.Orders.DTOs.Responses;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderCommand(Guid CustomerId, IReadOnlyList<CreateOrderItemRequest> Items) : IRequest<OrderResponse>;
