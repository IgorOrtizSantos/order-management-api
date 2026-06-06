using FluentValidation.TestHelper;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Application.Orders.DTOs.Requests;

namespace OrderManagement.UnitTests.Application.Orders.Validators;

public sealed class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public void ShouldHaveError_WhenCustomerIdIsEmpty()
    {
        var command = new CreateOrderCommand(Guid.Empty, new[] { new CreateOrderItemRequest("Product", 1, 10m) });
        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CustomerId);
    }

    [Fact]
    public void ShouldHaveError_WhenItemsIsEmpty()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), Array.Empty<CreateOrderItemRequest>());
        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    public void ShouldHaveError_WhenItemValuesAreInvalid(int quantity, decimal unitPrice)
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), new[] { new CreateOrderItemRequest("Product", quantity, unitPrice) });
        var result = _validator.TestValidate(command);
        result.ShouldHaveAnyValidationError();
    }
}
