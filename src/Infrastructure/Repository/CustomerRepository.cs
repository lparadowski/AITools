using ClaudeTools.Application.Interfaces;
using ClaudeTools.Domain.Entities;
using MongoDB.Driver;

namespace ClaudeTools.Infrastructure.Repository;

internal sealed class CustomerRepository(IMongoDatabase database) : ICustomerRepository
{
    private readonly IMongoCollection<Customer> _customers = database.GetCollection<Customer>("customers");

    public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _customers.Find(_ => true).ToListAsync(cancellationToken);
    }

    public async Task<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return await _customers.Find(c => c.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken)
    {
        await _customers.InsertOneAsync(customer, cancellationToken: cancellationToken);
        return customer;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await _customers.DeleteOneAsync(c => c.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }
}