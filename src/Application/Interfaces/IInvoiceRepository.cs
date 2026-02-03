using AITools.Domain.Entities;

namespace AITools.Application.Interfaces;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken);

    Task<Invoice?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<Invoice> CreateAsync(Invoice invoice, CancellationToken cancellationToken);

    Task<Invoice?> UpdateAsync(string id, Invoice invoice, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}