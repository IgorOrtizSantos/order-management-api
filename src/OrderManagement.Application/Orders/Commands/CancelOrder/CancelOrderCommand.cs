using MediatR;
using OrderManagement.Application.Orders.DTOs.Responses;

namespace OrderManagement.Application.Orders.Commands.CancelOrder;

public sealed record CancelOrderCommand(Guid Id) : IRequest<OrderResponse>;
