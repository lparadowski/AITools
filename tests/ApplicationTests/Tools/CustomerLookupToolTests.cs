using AITools.Application.Model.Enums;
using AITools.Application.Services;
using AITools.Application.Tools;
using AITools.Domain.Entities;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using FluentResults;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace ApplicationTests.Tools;

public class CustomerLookupToolTests
{
    private readonly IFixture _fixture;

    public CustomerLookupToolTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_return_customer_found_when_customer_exists()
    {
        //Arrange
        var customer = _fixture.Build<Customer>()
            .With(c => c.FirstName, "John")
            .With(c => c.LastName, "Smith")
            .With(c => c.Email, "john.smith@example.com")
            .Create();
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.FindByNameAsync(Arg.Any<string>())
            .Returns(Result.Ok<Customer?>(customer));
        var tool = _fixture.Create<CustomerLookupTool>();

        //Act
        var result = await tool.FindCustomer("John Smith");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CustomerFound);
        result.Message.Should().Contain("John Smith");
        result.Message.Should().Contain(customer.Email);
        result.Customer.Should().NotBeNull();
        result.Customer!.Id.Should().Be(customer.Id);

        await customerService.Received(1).FindByNameAsync(Arg.Is<string>(s => s == "John Smith"));
    }

    [Fact]
    public async Task Should_return_customer_not_found_with_suggestions_when_similar_names_exist()
    {
        //Arrange
        var similarNames = new List<string> { "Jon Smith", "John Smyth", "Johnny Smith" };
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.FindByNameAsync(Arg.Any<string>())
            .Returns(Result.Ok<Customer?>(null));
        customerService.GetSimilarCustomerNamesAsync(Arg.Any<string>())
            .Returns(similarNames);
        var tool = _fixture.Create<CustomerLookupTool>();

        //Act
        var result = await tool.FindCustomer("John Smith");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CustomerNotFound);
        result.Message.Should().Contain("couldn't find");
        result.Message.Should().Contain("John Smith");
        result.Message.Should().Contain("Did you mean:");
        result.Message.Should().Contain("'Jon Smith'");
        result.Customer.Should().BeNull();

        await customerService.Received(1).FindByNameAsync(Arg.Is<string>(s => s == "John Smith"));
        await customerService.Received(1).GetSimilarCustomerNamesAsync(Arg.Is<string>(s => s == "John Smith"));
    }

    [Fact]
    public async Task Should_return_customer_not_found_with_create_prompt_when_no_similar_names()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.FindByNameAsync(Arg.Any<string>())
            .Returns(Result.Ok<Customer?>(null));
        customerService.GetSimilarCustomerNamesAsync(Arg.Any<string>())
            .Returns(new List<string>());
        var tool = _fixture.Create<CustomerLookupTool>();

        //Act
        var result = await tool.FindCustomer("Zachary Williams");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.CustomerNotFound);
        result.Message.Should().Contain("couldn't find");
        result.Message.Should().Contain("Zachary Williams");
        result.Message.Should().Contain("Would you like me to create them first?");
        result.Customer.Should().BeNull();

        await customerService.Received(1).FindByNameAsync(Arg.Is<string>(s => s == "Zachary Williams"));
        await customerService.Received(1).GetSimilarCustomerNamesAsync(Arg.Is<string>(s => s == "Zachary Williams"));
    }

    [Fact]
    public async Task Should_return_error_when_find_by_name_fails()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.FindByNameAsync(Arg.Any<string>())
            .Returns(Result.Fail<Customer?>("Database connection failed"));
        var tool = _fixture.Create<CustomerLookupTool>();

        //Act
        var result = await tool.FindCustomer("John Smith");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.None);
        result.Message.Should().Contain("Error looking up customer");
        result.Message.Should().Contain("Database connection failed");

        await customerService.Received(1).FindByNameAsync(Arg.Is<string>(s => s == "John Smith"));
    }

    [Fact]
    public async Task Should_handle_exception_gracefully()
    {
        //Arrange
        var customerService = _fixture.Freeze<ICustomerService>();
        customerService.FindByNameAsync(Arg.Any<string>())
            .ThrowsAsync(new Exception("Unexpected error"));
        var tool = _fixture.Create<CustomerLookupTool>();

        //Act
        var result = await tool.FindCustomer("John Smith");

        //Assert
        result.Should().NotBeNull();
        result.IntentType.Should().Be(IntentType.None);
        result.Message.Should().Contain("Error looking up customer");
        result.Message.Should().Contain("Unexpected error");
    }
}