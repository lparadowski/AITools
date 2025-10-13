using AITools.Application.Interfaces;
using AITools.Application.Services;
using AITools.Domain.Entities;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ApplicationTests.Services;

public class CustomerServiceTests
{
    private readonly IFixture _fixture;

    public CustomerServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_return_customer_when_id_exists()
    {
        //Arrange
        var expectedCustomer = _fixture.Create<Customer>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(expectedCustomer);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.GetByIdAsync(expectedCustomer.Id!, default);

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(expectedCustomer.Id);
        result.Value.FirstName.Should().Be(expectedCustomer.FirstName);
        result.Value.LastName.Should().Be(expectedCustomer.LastName);

        await repository.Received(1).GetByIdAsync(Arg.Is<string>(id => id == expectedCustomer.Id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_customer_not_found()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Customer?)null);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.GetByIdAsync(customerId, default);

        //Assert
        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).GetByIdAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_all_customers()
    {
        //Arrange
        var expectedCustomers = _fixture.CreateMany<Customer>(5).ToList();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(expectedCustomers);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.GetAllAsync(default);

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(5);
        result.Value.Should().BeEquivalentTo(expectedCustomers);

        await repository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_create_customer_successfully()
    {
        //Arrange
        var customerToCreate = _fixture.Create<Customer>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.CreateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(customerToCreate);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.CreateAsync(customerToCreate, default);

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEquivalentTo(customerToCreate);

        await repository.Received(1).CreateAsync(Arg.Is<Customer>(c => c.Id == customerToCreate.Id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_update_existing_customer()
    {
        //Arrange
        var existingCustomer = _fixture.Create<Customer>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns(existingCustomer);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.UpdateAsync(existingCustomer.Id!, existingCustomer, default);

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(existingCustomer.Id);

        await repository.Received(1).UpdateAsync(Arg.Is<string>(id => id == existingCustomer.Id), Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_updating_non_existent_customer()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var customer = _fixture.Create<Customer>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.UpdateAsync(Arg.Any<string>(), Arg.Any<Customer>(), Arg.Any<CancellationToken>())
            .Returns((Customer?)null);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.UpdateAsync(customerId, customer, default);

        //Assert
        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).UpdateAsync(Arg.Is<string>(id => id == customerId), Arg.Any<Customer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_delete_existing_customer()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.DeleteAsync(customerId, default);

        //Assert
        result.IsSuccess.Should().BeTrue();

        await repository.Received(1).DeleteAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_deleting_non_existent_customer()
    {
        //Arrange
        var customerId = _fixture.Create<string>();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.DeleteAsync(customerId, default);

        //Assert
        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).DeleteAsync(Arg.Is<string>(id => id == customerId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_find_customer_by_full_name()
    {
        //Arrange
        var expectedCustomer = _fixture.Build<Customer>()
            .With(c => c.FirstName, "John")
            .With(c => c.LastName, "Smith")
            .Create();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetByNameAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(expectedCustomer);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.FindByNameAsync("John Smith");

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FirstName.Should().Be("John");
        result.Value!.LastName.Should().Be("Smith");

        await repository.Received(1).GetByNameAsync(Arg.Is<string>(s => s == "John"), Arg.Is<string>(s => s == "Smith"));
    }

    [Fact]
    public async Task Should_return_null_when_customer_not_found_by_name()
    {
        //Arrange
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetByNameAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns((Customer?)null);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.FindByNameAsync("John Smith");

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeNull();

        await repository.Received(1).GetByNameAsync(Arg.Is<string>(s => s == "John"), Arg.Is<string>(s => s == "Smith"));
    }

    [Fact]
    public async Task Should_return_error_when_name_has_only_one_part()
    {
        //Arrange
        var repository = _fixture.Freeze<ICustomerRepository>();
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.FindByNameAsync("John");

        //Assert
        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Message.Should().Be("Please provide both first and last name");

        await repository.DidNotReceive().GetByNameAsync(Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public async Task Should_handle_multi_part_last_names()
    {
        //Arrange
        var expectedCustomer = _fixture.Build<Customer>()
            .With(c => c.FirstName, "Mary")
            .With(c => c.LastName, "Jane Smith")
            .Create();
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetByNameAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(expectedCustomer);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.FindByNameAsync("Mary Jane Smith");

        //Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FirstName.Should().Be("Mary");
        result.Value!.LastName.Should().Be("Jane Smith");

        await repository.Received(1).GetByNameAsync(Arg.Is<string>(s => s == "Mary"), Arg.Is<string>(s => s == "Jane Smith"));
    }

    [Fact]
    public async Task Should_return_similar_customer_names()
    {
        //Arrange
        var customers = new List<Customer>
        {
            _fixture.Build<Customer>().With(c => c.FirstName, "John").With(c => c.LastName, "Smith").Create(),
            _fixture.Build<Customer>().With(c => c.FirstName, "Jon").With(c => c.LastName, "Smith").Create(),
            _fixture.Build<Customer>().With(c => c.FirstName, "Jane").With(c => c.LastName, "Doe").Create(),
            _fixture.Build<Customer>().With(c => c.FirstName, "Johnny").With(c => c.LastName, "Smyth").Create(),
        };
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(customers);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.GetSimilarCustomerNamesAsync("John Smith");

        //Assert
        result.Should().NotBeEmpty();
        result.Should().Contain("John Smith");
        result.Should().HaveCountLessOrEqualTo(3); // Returns top 3 matches

        await repository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_empty_list_when_no_similar_names_found()
    {
        //Arrange
        var customers = new List<Customer>
        {
            _fixture.Build<Customer>().With(c => c.FirstName, "Jane").With(c => c.LastName, "Doe").Create(),
            _fixture.Build<Customer>().With(c => c.FirstName, "Bob").With(c => c.LastName, "Johnson").Create(),
        };
        var repository = _fixture.Freeze<ICustomerRepository>();
        repository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(customers);
        var service = _fixture.Create<CustomerService>();

        //Act
        var result = await service.GetSimilarCustomerNamesAsync("Zachary Williams");

        //Assert
        result.Should().BeEmpty();

        await repository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }
}