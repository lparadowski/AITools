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

public class CreateCustomerToolTests
{
    private readonly IFixture _fixture;

    public CreateCustomerToolTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_create_customer_successfully_with_birth_date()
    {
        //Arrange
        var customer = _fixture.Build<Customer>()
            .With(c => c.FirstName, "Jane")
            .With(c => c.LastName, "Doe")
            .With(c => c.Email, "jane.doe@example.com")
            .With(c => c.PhoneNumber, "555-1234")
            .With(c => c.DateOfBirth, new DateTime(1990, 5, 15, 0, 0, 0, DateTimeKind.Utc))
            .Create();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(customer));
        var tool = _fixture.Create<CreateCustomerTool>();

        //Act
        var result = await tool.CreateCustomerAsync("Jane", "Doe", "1990-05-15", "jane.doe@example.com", "555-1234");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CreateCustomer);
        result.Message.Should().Contain("Jane Doe");
        result.Message.Should().Contain("created successfully");
        result.Customer.Should().NotBeNull();
        result.Customer!.FirstName.Should().Be("Jane");
        result.Customer.LastName.Should().Be("Doe");

        await customerService.Received(1).CreateAsync(
            Arg.Is<Customer>(c =>
                c.FirstName == "Jane" &&
                c.LastName == "Doe" &&
                c.Email == "jane.doe@example.com" &&
                c.PhoneNumber == "555-1234" &&
                c.DateOfBirth.HasValue
            ),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Should_create_customer_successfully_without_birth_date()
    {
        //Arrange
        var customer = _fixture.Build<Customer>()
            .With(c => c.FirstName, "John")
            .With(c => c.LastName, "Smith")
            .With(c => c.Email, "john.smith@example.com")
            .With(c => c.PhoneNumber, "555-5678")
            .Without(c => c.DateOfBirth)
            .Create();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Ok(customer));
        var tool = _fixture.Create<CreateCustomerTool>();

        //Act
        var result = await tool.CreateCustomerAsync("John", "Smith", "", "john.smith@example.com", "555-5678");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CreateCustomer);
        result.Message.Should().Contain("John Smith");
        result.Message.Should().Contain("created successfully");
        result.Customer.Should().NotBeNull();

        await customerService.Received(1).CreateAsync(
            Arg.Is<Customer>(c =>
                c.FirstName == "John" &&
                c.LastName == "Smith" &&
                c.DateOfBirth == null
            ),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task Should_return_error_when_create_fails()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fail<Customer>("Database error"));
        var tool = _fixture.Create<CreateCustomerTool>();

        //Act
        var result = await tool.CreateCustomerAsync("John", "Doe", "1990-01-01", "john@example.com", "555-0000");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CreateCustomer);
        result.Message.Should().Be("Error creating Customer");
        result.Customer.Should().BeNull();

        await customerService.Received(1).CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_handle_invalid_date_format()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        var tool = _fixture.Create<CreateCustomerTool>();

        //Act
        var result = await tool.CreateCustomerAsync("John", "Doe", "invalid-date", "john@example.com", "555-0000");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CreateCustomer);
        result.Message.Should().Contain("Error creating customer");
        result.Customer.Should().BeNull();

        await customerService.DidNotReceive().CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_handle_exception_gracefully()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns<Result<Customer>>(x => throw new Exception("Unexpected error"));
        var tool = _fixture.Create<CreateCustomerTool>();

        //Act
        var result = await tool.CreateCustomerAsync("John", "Doe", "1990-01-01", "john@example.com", "555-0000");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CreateCustomer);
        result.Message.Should().Contain("Error creating customer");
        result.Message.Should().Contain("Unexpected error");
        result.Customer.Should().BeNull();
    }
}
