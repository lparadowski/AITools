using AITools.Application.Interfaces;\using AITools.Domain.Entities;

namespace AITools.Application.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;

    public InvoiceService(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<IEnumerable<Invoice>> GetAllAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice?> GetByIdAsync(string id)
    {
        return await _invoiceRepository.GetByIdAsync(id);
    }

    public async Task<Invoice> CreateAsync(Invoice invoice)
    {
        invoice.CreatedAt = DateTime.UtcNow;
        invoice.UpdatedAt = DateTime.UtcNow;
        return await _invoiceRepository.CreateAsync(invoice);
    }

    public async Task<Invoice?> UpdateAsync(string id, Invoice invoice)
    {
        invoice.UpdatedAt = DateTime.UtcNow;
        return await _invoiceRepository.UpdateAsync(id, invoice);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        return await _invoiceRepository.DeleteAsync(id);
    }
}