using AITools.Domain.Entities;

namespace AITools.Application.Interfaces;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken);

    Task<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken);

    Task<Customer?> UpdateAsync(string id, Customer customer, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);

    Task<Customer?> GetByNameAsync(string firstName, string lastName);
}