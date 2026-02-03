using AITools.Domain.Entities;

namespace AITools.Application.Interfaces;

public interface IInvoiceRepository
{
    Task<IEnumerable<Invoice>> GetAllAsync();
    Task<Invoice?> GetByIdAsync(string id);
    Task<Invoice> CreateAsync(Invoice invoice);
    Task<Invoice?> UpdateAsync(string id, Invoice invoice);
    Task<bool> DeleteAsync(string id);
}