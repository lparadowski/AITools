using Asp.Versioning;
using ClaudeTools.API.Extensions;
using ClaudeTools.API.Requests;
using ClaudeTools.API.Response;
using ClaudeTools.Application.Services;
using ClaudeTools.Domain.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeTools.API.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
[AllowAnonymous]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<Results<Ok<List<CustomerResponse>>, BadRequest, ProblemHttpResult>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await customerService.GetAllAsync(cancellationToken);
        return result.ToGetResult<Customer, CustomerResponse>(c => c.Adapt<CustomerResponse>());
    }

    [HttpGet("{id}")]
    public async Task<Results<Ok<CustomerResponse>, BadRequest, NotFound, ProblemHttpResult>> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var result = await customerService.GetByIdAsync(id, cancellationToken);
        return result.ToGetResult(c => c.Adapt<CustomerResponse>());
    }

    [HttpPost]
    public async Task<Results<Created<CustomerResponse>, BadRequest, ProblemHttpResult>> CreateAsync([FromBody] CustomerRequest customer, CancellationToken cancellationToken)
    {
        var result = await customerService.CreateAsync(customer.Adapt<Customer>(), cancellationToken);
        return result.ToPostResult(c => c.Adapt<CustomerResponse>());
    }

    [HttpDelete("{id}")]
    public async Task<Results<NoContent, BadRequest, NotFound, ProblemHttpResult>> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await customerService.DeleteAsync(id, cancellationToken);
        return result.ToDeleteResult();
    }
}