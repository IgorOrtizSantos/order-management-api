using FluentAssertions;
using Moq;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Exceptions;
using OrderManagement.Application.Orders.Commands.CancelOrder;
using OrderManagement.Domain.Common.Exceptions;
using OrderManagement.Domain.Orders.Entities;

namespace OrderManagement.UnitTests.Application.Orders.Commands;

public sealed class CancelOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCancelOrder_WhenOrderExistsAndIsPending()
    {
        var order = Order.Create(Guid.NewGuid(), new[] { OrderItem.Create("Product", 1, 10m) }, DateTime.UtcNow);
        var repository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        repository.Setup(x => x.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var handler = new CancelOrderCommandHandler(repository.Object, unitOfWork.Object);
        var response = await handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);

        response.Status.Should().Be("Cancelled");
        repository.Verify(x => x.Update(order), Times.Once);
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenOrderDoesNotExist()
    {
        var repository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var id = Guid.NewGuid();
        repository.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((Order?)null);

        var handler = new CancelOrderCommandHandler(repository.Object, unitOfWork.Object);
        var act = async () => await handler.Handle(new CancelOrderCommand(id), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Order not found");
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenOrderIsNotPending()
    {
        var order = Order.Create(Guid.NewGuid(), new[] { OrderItem.Create("Product", 1, 10m) }, DateTime.UtcNow);
        order.Cancel();
        var repository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        repository.Setup(x => x.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        var handler = new CancelOrderCommandHandler(repository.Object, unitOfWork.Object);
        var act = async () => await handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("Only pending orders can be cancelled");
    }
}
