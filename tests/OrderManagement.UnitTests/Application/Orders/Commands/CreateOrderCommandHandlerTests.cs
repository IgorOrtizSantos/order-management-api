using FluentAssertions;
using Moq;
using OrderManagement.Application.Abstractions.Clock;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Application.Orders.DTOs.Requests;
using OrderManagement.Domain.Orders.Entities;

namespace OrderManagement.UnitTests.Application.Orders.Commands;

public sealed class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateOrder_AndReturnResponse()
    {
        var repository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var clock = new Mock<IDateTimeProvider>();
        clock.Setup(x => x.UtcNow).Returns(new DateTime(2026, 6, 5, 14, 0, 0, DateTimeKind.Utc));

        var handler = new CreateOrderCommandHandler(repository.Object, unitOfWork.Object, clock.Object);
        var command = new CreateOrderCommand(Guid.NewGuid(), new[] { new CreateOrderItemRequest("Product", 2, 10m) });

        var response = await handler.Handle(command, CancellationToken.None);

        response.Id.Should().NotBeEmpty();
        response.TotalAmount.Should().Be(20m);
        response.Status.Should().Be("Pending");
        repository.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
