using AITools.Application.Interfaces;
using AITools.Domain.Entities;
using MongoDB.Driver;

namespace AITools.Infrastructure.Repository;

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

    public async Task<Customer?> UpdateAsync(string id, Customer customer, CancellationToken cancellationToken)
    {
        customer.Id = id;
        var result = await _customers.ReplaceOneAsync(c => c.Id == id, customer, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0 ? customer : null;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await _customers.DeleteOneAsync(c => c.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }

    public async Task<Customer?> GetByNameAsync(string firstName, string lastName)
    {
        var filter = Builders<Customer>.Filter.And(
            Builders<Customer>.Filter.Regex(c => c.FirstName, new MongoDB.Bson.BsonRegularExpression($"^{firstName}$", "i")),
            Builders<Customer>.Filter.Regex(c => c.LastName, new MongoDB.Bson.BsonRegularExpression($"^{lastName}$", "i"))
        );
        return await _customers.Find(filter).FirstOrDefaultAsync();
    }
}