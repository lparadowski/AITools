using ClaudeTools.Application.Interfaces;
using ClaudeTools.Application.ResultErrors;
using ClaudeTools.Domain.Entities;
using FluentResults;

namespace ClaudeTools.Application.Services;

public interface ICustomerService
{
    Task<Result<List<Customer>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<Customer>> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(string id, CancellationToken cancellationToken);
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

    public async Task<Result> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var deleted = await customerRepository.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return Result.Fail(new EntityDoesNotExistError());
        }

        return Result.Ok();
    }
}