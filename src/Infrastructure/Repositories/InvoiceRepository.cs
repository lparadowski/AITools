using AITools.Application.Interfaces;
using AITools.Domain.Entities;

namespace AITools.Infrastructure.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly List<Invoice> _invoices = new();

    public Task<IEnumerable<Invoice>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Invoice>>(_invoices);
    }

    public Task<Invoice?> GetByIdAsync(string id)
    {
        var invoice = _invoices.FirstOrDefault(i => i.Id == id);
        return Task.FromResult(invoice);
    }

    public Task<Invoice> CreateAsync(Invoice invoice)
    {
        invoice.Id = Guid.NewGuid().ToString();
        _invoices.Add(invoice);
        return Task.FromResult(invoice);
    }

    public Task<Invoice?> UpdateAsync(string id, Invoice invoice)
    {
        var existingInvoice = _invoices.FirstOrDefault(i => i.Id == id);
        if (existingInvoice == null)
        {
            return Task.FromResult<Invoice?>(null);
        }

        existingInvoice.ReferenceNumber = invoice.ReferenceNumber;
        existingInvoice.Amount = invoice.Amount;
        existingInvoice.Status = invoice.Status;
        existingInvoice.EmissionDate = invoice.EmissionDate;
        existingInvoice.UpdatedAt = invoice.UpdatedAt;

        return Task.FromResult<Invoice?>(existingInvoice);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var invoice = _invoices.FirstOrDefault(i => i.Id == id);
        if (invoice == null)
        {
            return Task.FromResult(false);
        }

        _invoices.Remove(invoice);
        return Task.FromResult(true);
    }
}