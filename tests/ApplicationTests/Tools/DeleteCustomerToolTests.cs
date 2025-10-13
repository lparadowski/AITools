using AITools.Application.Model.Enums;
using AITools.Application.Services;
using AITools.Application.Tools;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using FluentResults;
using NSubstitute;
using Xunit;

namespace ApplicationTests.Tools;

public class DeleteCustomerToolTests
{
    private readonly IFixture _fixture;

    public DeleteCustomerToolTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_delete_customer_successfully()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok());
        var tool = _fixture.Create<DeleteCustomerTool>();

        //Act
        var result = await tool.DeleteCustomerAsync(customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.DeleteCustomer);
        result.Message.Should().Be("Customer deleted successfully!");
        result.Customer.Should().BeNull();

        await customerService.Received(1).DeleteAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_customer_does_not_exist()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fail("Customer not found"));
        var tool = _fixture.Create<DeleteCustomerTool>();

        //Act
        var result = await tool.DeleteCustomerAsync(customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.DeleteCustomer);
        result.Message.Should().Contain($"Customer with ID {customerId} does not exist");
        result.Customer.Should().BeNull();

        await customerService.Received(1).DeleteAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_handle_exception_gracefully()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<Result>(x => throw new Exception("Unexpected error"));
        var tool = _fixture.Create<DeleteCustomerTool>();

        //Act
        var result = await tool.DeleteCustomerAsync(customerId);

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.DeleteCustomer);
        result.Message.Should().Contain("Error deleting customer");
        result.Message.Should().Contain("Unexpected error");
        result.Customer.Should().BeNull();
    }
}
