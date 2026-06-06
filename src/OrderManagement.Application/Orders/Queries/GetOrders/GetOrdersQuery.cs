using MediatR;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Orders.DTOs.Responses;

namespace OrderManagement.Application.Orders.Queries.GetOrders;

public sealed record GetOrdersQuery(int Page = 1, int PageSize = 10) : IRequest<PagedResponse<OrderResponse>>;
