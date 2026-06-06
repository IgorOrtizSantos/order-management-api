using MediatR;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Mapping;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Orders.DTOs.Responses;

namespace OrderManagement.Application.Orders.Queries.GetOrders;

public sealed class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, PagedResponse<OrderResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersQueryHandler(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<PagedResponse<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetPagedAsync(request.Page, request.PageSize, cancellationToken);
        var total = await _orderRepository.CountAsync(cancellationToken);
        return new PagedResponse<OrderResponse>(orders.Select(x => x.ToResponse()).ToList(), request.Page, request.PageSize, total);
    }
}
