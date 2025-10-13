using AITools.Application.Model.Enums;
using AITools.Application.Services;
using AITools.Application.Tools;
using AITools.Domain.Entities;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using FluentResults;
using NSubstitute;
using Xunit;

namespace ApplicationTests.Tools;

public class UpdateCustomerToolTests
{
    private readonly IFixture _fixture;

    public UpdateCustomerToolTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_update_customer_successfully()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var existingCustomer = _fixture.Build<Customer>()
            .With(c => c.Id, customerId)
            .With(c => c.FirstName, "John")
            .With(c => c.LastName, "Doe")
            .Create();
        var updatedCustomer = _fixture.Build<Customer>()
            .With(c => c.Id, customerId)
            .With(c => c.FirstName, "Jane")
            .With(c => c.LastName, "Smith")
            .With(c => c.Email, "jane.smith@example.com")
            .With(c => c.PhoneNumber, "555-9999")
            .Create();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(existingCustomer));
        customerService.UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(updatedCustomer));
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "1985-03-20", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Contain("Jane Smith");
        result.Message.Should().Contain("updated successfully");
        result.Customer.Should().NotBeNull();
        result.Customer!.Id.Should().Be(customerId);

        await customerService.Received(1).GetByIdAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
        await customerService.Received(1).UpdateAsync(
            Arg.Is<string>(id => id == customerId),
            Arg.Is<Customer>(c =>
                c.FirstName == "Jane" &&
                c.LastName == "Smith" &&
                c.Email == "jane.smith@example.com" &&
                c.PhoneNumber == "555-9999"
            ),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Should_return_error_when_customer_does_not_exist()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fail<Customer>("Customer not found"));
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "1985-03-20", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Contain($"Customer with ID {customerId} does not exist");
        result.Customer.Should().BeNull();

        await customerService.Received(1).GetByIdAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
        await customerService.DidNotReceive().UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_update_fails()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var existingCustomer = _fixture.Create<Customer>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(existingCustomer));
        customerService.UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fail<Customer>("Update failed"));
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "1985-03-20", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Be("Error updating Customer");
        result.Customer.Should().BeNull();

        await customerService.Received(1).UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_update_customer_without_birth_date()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var existingCustomer = _fixture.Create<Customer>();
        var updatedCustomer = _fixture.Build<Customer>()
            .With(c => c.Id, customerId)
            .Without(c => c.DateOfBirth)
            .Create();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(existingCustomer));
        customerService.UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(updatedCustomer));
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Contain("updated successfully");
        result.Customer.Should().NotBeNull();

        await customerService.Received(1).UpdateAsync(
            Arg.Any<string>(),
            Arg.Is<Customer>(c => c.DateOfBirth == null),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Should_handle_invalid_date_format()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "invalid-date", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Contain("Error updating customer");
        result.Customer.Should().BeNull();

        await customerService.DidNotReceive().GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await customerService.DidNotReceive().UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_handle_exception_gracefully()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<Result<Customer>>(x => throw new Exception("Unexpected error"));
        var tool = _fixture.Create<UpdateCustomerTool>();

        //Act
        var result = await tool.UpdateCustomerAsync("Jane", "Smith", "1985-03-20", "jane.smith@example.com", "555-9999", customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.UpdateCustomer);
        result.Message.Should().Contain("Error updating customer");
        result.Message.Should().Contain("Unexpected error");
        result.Customer.Should().BeNull();
    }
}
