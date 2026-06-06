using FluentAssertions;
using OrderManagement.Domain.Common.Exceptions;
using OrderManagement.Domain.Orders.Entities;
using OrderManagement.Domain.Orders.Enums;

namespace OrderManagement.UnitTests.Domain;

public sealed class OrderTests
{
    [Fact]
    public void Create_ShouldCalculateTotalAmountInsideDomain()
    {
        var items = new[]
        {
            OrderItem.Create("Product A", 2, 10m),
            OrderItem.Create("Product B", 3, 5m)
        };

        var order = Order.Create(Guid.NewGuid(), items, DateTime.UtcNow);

        order.TotalAmount.Should().Be(35m);
        order.Status.Should().Be(OrderStatus.Pending);
    }

    [Fact]
    public void Create_ShouldThrow_WhenThereAreNoItems()
    {
        var act = () => Order.Create(Guid.NewGuid(), Array.Empty<OrderItem>(), DateTime.UtcNow);
        act.Should().Throw<DomainException>().WithMessage("Order must have at least one item");
    }

    [Fact]
    public void Cancel_ShouldChangeStatusToCancelled_WhenPending()
    {
        var order = Order.Create(Guid.NewGuid(), new[] { OrderItem.Create("Product", 1, 10m) }, DateTime.UtcNow);
        order.Cancel();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ShouldThrow_WhenAlreadyCancelled()
    {
        var order = Order.Create(Guid.NewGuid(), new[] { OrderItem.Create("Product", 1, 10m) }, DateTime.UtcNow);
        order.Cancel();
        var act = order.Cancel;
        act.Should().Throw<DomainException>().WithMessage("Only pending orders can be cancelled");
    }
}
