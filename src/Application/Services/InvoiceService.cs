using AITools.Application.Interfaces;
using AITools.Application.ResultErrors;
using AITools.Domain.Entities;
using FluentResults;

namespace AITools.Application.Services;

public interface IInvoiceService
{
    Task<Result<List<Invoice>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<Invoice>> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<Result<Invoice>> CreateAsync(Invoice invoice, CancellationToken cancellationToken);

    Task<Result<Invoice>> UpdateAsync(string id, Invoice invoice, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(string id, CancellationToken cancellationToken);
}

public class InvoiceService(IInvoiceRepository invoiceRepository) : IInvoiceService
{
    public async Task<Result<List<Invoice>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await invoiceRepository.GetAllAsync(cancellationToken);
        return Result.Ok(result);
    }

    public async Task<Result<Invoice>> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var result = await invoiceRepository.GetByIdAsync(id, cancellationToken);

        if (result == null)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok(result);
    }

    public async Task<Result<Invoice>> CreateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        invoice.CreatedAt = DateTime.UtcNow;
        invoice.UpdatedAt = DateTime.UtcNow;
        var result = await invoiceRepository.CreateAsync(invoice, cancellationToken);
        return Result.Ok(result);
    }

    public async Task<Result<Invoice>> UpdateAsync(string id, Invoice invoice, CancellationToken cancellationToken)
    {
        invoice.UpdatedAt = DateTime.UtcNow;
        var result = await invoiceRepository.UpdateAsync(id, invoice, cancellationToken);

        if (result == null)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok(result);
    }

    public async Task<Result> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var deleted = await invoiceRepository.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok();
    }
}