using FluentValidation.TestHelper;
using OrderManagement.Application.Orders.Commands.CancelOrder;

namespace OrderManagement.UnitTests.Application.Orders.Validators;

public sealed class CancelOrderCommandValidatorTests
{
    [Fact]
    public void ShouldHaveError_WhenIdIsEmpty()
    {
        var validator = new CancelOrderCommandValidator();
        validator.TestValidate(new CancelOrderCommand(Guid.Empty)).ShouldHaveValidationErrorFor(x => x.Id);
    }
}
