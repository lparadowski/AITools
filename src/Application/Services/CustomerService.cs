using AITools.Application.Helpers;
using AITools.Application.Interfaces;
using AITools.Application.ResultErrors;
using AITools.Domain.Entities;
using FluentResults;

namespace AITools.Application.Services;

public interface ICustomerService
{
    Task<Result<List<Customer>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<Customer>> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken);

    Task<Result<Customer>> UpdateAsync(string id, Customer customer, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(string id, CancellationToken cancellationToken);

    Task<List<string>> GetSimilarCustomerNamesAsync(string searchName);

    Task<Result<Customer?>> FindByNameAsync(string fullName);
}

public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public async Task<Result<List<Customer>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await customerRepository.GetAllAsync(cancellationToken);
        return Result.Ok(result);
    }

    public async Task<Result<Customer>> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var result = await customerRepository.GetByIdAsync(id, cancellationToken);

        if (result == null)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok(result);
    }

    public async Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken)
    {
        var result = await customerRepository.CreateAsync(customer, cancellationToken);
        return Result.Ok(result);
    }

    public async Task<Result<Customer>> UpdateAsync(string id, Customer customer, CancellationToken cancellationToken)
    {
        var result = await customerRepository.UpdateAsync(id, customer, cancellationToken);

        if (result == null)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok(result);
    }

    public async Task<Result> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var deleted = await customerRepository.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok();
    }

    public async Task<Result<Customer?>> FindByNameAsync(string fullName)
    {
        // Parse "John Smith" into "John" and "Smith"
        var nameParts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (nameParts.Length < 2)
        {
            return Result.Fail("Please provide both first and last name");
        }

        var firstName = nameParts[0];
        var lastName = string.Join(" ", nameParts[1..]); // Handle cases like "Mary Jane Smith"

        var customer = await customerRepository.GetByNameAsync(firstName, lastName);
        return Result.Ok(customer);
    }

    public async Task<List<string>> GetSimilarCustomerNamesAsync(string searchName)
    {
        var allCustomers = await customerRepository.GetAllAsync(default);
        var similarNames = new List<string>();

        foreach (var customer in allCustomers)
        {
            var confidence = StringSimilarity.CalculateNameSimilarity(searchName, customer.DisplayName);
            if (confidence >= 0.6) // 60%+ similarity threshold
            {
                similarNames.Add(customer.DisplayName);
            }
        }

        // Return top 3 matches, sorted by similarity
        return similarNames
            .OrderByDescending(name => StringSimilarity.CalculateNameSimilarity(searchName, name))
            .Take(3)
            .ToList();
    }
}