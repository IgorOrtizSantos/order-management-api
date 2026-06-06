using MediatR;
using OrderManagement.Application.Abstractions.Clock;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Mapping;
using OrderManagement.Application.Orders.DTOs.Responses;
using OrderManagement.Domain.Orders.Entities;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IDateTimeProvider dateTimeProvider)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var items = request.Items.Select(item => OrderItem.Create(item.ProductName, item.Quantity, item.UnitPrice));
        var order = Order.Create(request.CustomerId, items, _dateTimeProvider.UtcNow);

        await _orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.ToResponse();
    }
}
