using OrderManagement.Domain.Common.Exceptions;
using OrderManagement.Domain.Common.GuardClauses;
using OrderManagement.Domain.Orders.Enums;

namespace OrderManagement.Domain.Orders.Entities;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    private Order() { }

    private Order(Guid id, Guid customerId, IEnumerable<OrderItem> items, DateTime createdAt)
    {
        Guard.AgainstEmpty(id, "Order id is required");
        Guard.AgainstEmpty(customerId, "Customer id is required");

        var orderItems = items?.ToList() ?? [];
        if (orderItems.Count == 0)
        {
            throw new DomainException("Order must have at least one item");
        }

        Id = id;
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAt = createdAt;
        _items.AddRange(orderItems);
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(item => item.Total);

    public static Order Create(Guid customerId, IEnumerable<OrderItem> items, DateTime createdAt)
        => new(Guid.NewGuid(), customerId, items, createdAt);

    public void Cancel()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new DomainException("Only pending orders can be cancelled");
        }

        Status = OrderStatus.Cancelled;
    }
}
