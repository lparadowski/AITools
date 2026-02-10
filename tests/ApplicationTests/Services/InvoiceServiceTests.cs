using AITools.Application.Interfaces;
using AITools.Application.Services;
using AITools.Domain.Entities;
using AITools.Domain.Enums;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace ApplicationTests.Services;

public class InvoiceServiceTests
{
    private readonly IFixture _fixture;

    public InvoiceServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_return_invoice_when_id_exists()
    {
        var expectedInvoice = _fixture.Create<Invoice>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(expectedInvoice);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.GetByIdAsync(expectedInvoice.Id!, default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(expectedInvoice.Id);
        result.Value.ReferenceNumber.Should().Be(expectedInvoice.ReferenceNumber);
        result.Value.Amount.Should().Be(expectedInvoice.Amount);

        await repository.Received(1).GetByIdAsync(Arg.Is<string>(id => id == expectedInvoice.Id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_invoice_not_found()
    {
        var invoiceId = _fixture.Create<string>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Invoice?)null);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.GetByIdAsync(invoiceId, default);

        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).GetByIdAsync(Arg.Is<string>(id => id == invoiceId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_all_invoices()
    {
        var expectedInvoices = _fixture.CreateMany<Invoice>(5).ToList();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(expectedInvoices);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.GetAllAsync(default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(5);
        result.Value.Should().BeEquivalentTo(expectedInvoices);

        await repository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_create_invoice_successfully()
    {
        var invoiceToCreate = _fixture.Create<Invoice>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.CreateAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>())
            .Returns(invoiceToCreate);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.CreateAsync(invoiceToCreate, default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEquivalentTo(invoiceToCreate);

        await repository.Received(1).CreateAsync(Arg.Is<Invoice>(i => i.Id == invoiceToCreate.Id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_update_existing_invoice()
    {
        var existingInvoice = _fixture.Create<Invoice>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.UpdateAsync(Arg.Any<string>(), Arg.Any<Invoice>(), Arg.Any<CancellationToken>())
            .Returns(existingInvoice);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.UpdateAsync(existingInvoice.Id!, existingInvoice, default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(existingInvoice.Id);

        await repository.Received(1).UpdateAsync(Arg.Is<string>(id => id == existingInvoice.Id), Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_updating_non_existent_invoice()
    {
        var invoiceId = _fixture.Create<string>();
        var invoice = _fixture.Create<Invoice>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.UpdateAsync(Arg.Any<string>(), Arg.Any<Invoice>(), Arg.Any<CancellationToken>())
            .Returns((Invoice?)null);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.UpdateAsync(invoiceId, invoice, default);

        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).UpdateAsync(Arg.Is<string>(id => id == invoiceId), Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_delete_existing_invoice()
    {
        var invoiceId = _fixture.Create<string>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.DeleteAsync(invoiceId, default);

        result.IsSuccess.Should().BeTrue();

        await repository.Received(1).DeleteAsync(Arg.Is<string>(id => id == invoiceId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_return_error_when_deleting_non_existent_invoice()
    {
        var invoiceId = _fixture.Create<string>();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);
        var service = _fixture.Create<InvoiceService>();

        var result = await service.DeleteAsync(invoiceId, default);

        result.IsFailed.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Should().BeOfType<AITools.Application.ResultErrors.EntityDoesNotExistError>();

        await repository.Received(1).DeleteAsync(Arg.Is<string>(id => id == invoiceId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_set_created_and_updated_timestamps_on_create()
    {
        var invoiceToCreate = _fixture.Build<Invoice>()
            .With(i => i.CreatedAt, DateTime.MinValue)
            .With(i => i.UpdatedAt, DateTime.MinValue)
            .Create();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.CreateAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<Invoice>());
        var service = _fixture.Create<InvoiceService>();

        var result = await service.CreateAsync(invoiceToCreate, default);

        result.IsSuccess.Should().BeTrue();
        await repository.Received(1).CreateAsync(
            Arg.Is<Invoice>(i => i.CreatedAt > DateTime.MinValue && i.UpdatedAt > DateTime.MinValue),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_update_timestamp_on_update()
    {
        var existingInvoice = _fixture.Build<Invoice>()
            .With(i => i.UpdatedAt, DateTime.UtcNow.AddDays(-1))
            .Create();
        var repository = _fixture.Freeze<IInvoiceRepository>();
        repository.UpdateAsync(Arg.Any<string>(), Arg.Any<Invoice>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<Invoice>());
        var service = _fixture.Create<InvoiceService>();

        var result = await service.UpdateAsync(existingInvoice.Id!, existingInvoice, default);

        result.IsSuccess.Should().BeTrue();
        await repository.Received(1).UpdateAsync(
            Arg.Any<string>(),
            Arg.Is<Invoice>(i => i.UpdatedAt > existingInvoice.UpdatedAt),
            Arg.Any<CancellationToken>());
    }
}