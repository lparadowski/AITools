using AITools.Application.Interfaces;
using AITools.Domain.Entities;
using MongoDB.Driver;

namespace AITools.Infrastructure.Repository;

internal sealed class InvoiceRepository(IMongoDatabase database) : IInvoiceRepository
{
    private readonly IMongoCollection<Invoice> _invoices = database.GetCollection<Invoice>("invoices");

    public async Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _invoices.Find(_ => true).ToListAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return await _invoices.Find(i => i.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Invoice> CreateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        await _invoices.InsertOneAsync(invoice, cancellationToken: cancellationToken);
        return invoice;
    }

    public async Task<Invoice?> UpdateAsync(string id, Invoice invoice, CancellationToken cancellationToken)
    {
        invoice.Id = id;
        var result = await _invoices.ReplaceOneAsync(i => i.Id == id, invoice, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0 ? invoice : null;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await _invoices.DeleteOneAsync(i => i.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }
}