using MediatR;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Exceptions;
using OrderManagement.Application.Common.Mapping;
using OrderManagement.Application.Orders.DTOs.Responses;

namespace OrderManagement.Application.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Order not found");

        return order.ToResponse();
    }
}
