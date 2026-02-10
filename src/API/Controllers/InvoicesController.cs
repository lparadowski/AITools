using AITools.API.Extensions;
using AITools.API.Requests;
using AITools.API.Response;
using AITools.Application.Services;
using AITools.Domain.Entities;
using Asp.Versioning;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AITools.API.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
[AllowAnonymous]
public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<Results<Ok<List<InvoiceResponse>>, BadRequest, ProblemHttpResult>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await invoiceService.GetAllAsync(cancellationToken);
        return result.ToGetResult<Invoice, InvoiceResponse>(i => i.Adapt<InvoiceResponse>());
    }

    [HttpGet("{id}")]
    public async Task<Results<Ok<InvoiceResponse>, BadRequest, NotFound, ProblemHttpResult>> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var result = await invoiceService.GetByIdAsync(id, cancellationToken);
        return result.ToGetResult(i => i.Adapt<InvoiceResponse>());
    }

    [HttpPost]
    public async Task<Results<Created<InvoiceResponse>, BadRequest, ProblemHttpResult>> CreateAsync([FromBody] InvoiceRequest invoice, CancellationToken cancellationToken)
    {
        var result = await invoiceService.CreateAsync(invoice.Adapt<Invoice>(), cancellationToken);
        return result.ToPostResult(i => i.Adapt<InvoiceResponse>());
    }

    [HttpPut("{id}")]
    public async Task<Results<Ok<InvoiceResponse>, BadRequest, NotFound, ProblemHttpResult>> UpdateAsync(string id, [FromBody] InvoiceRequest invoice, CancellationToken cancellationToken)
    {
        var result = await invoiceService.UpdateAsync(id, invoice.Adapt<Invoice>(), cancellationToken);
        return result.ToPutResult(i => i.Adapt<InvoiceResponse>());
    }

    [HttpDelete("{id}")]
    public async Task<Results<NoContent, BadRequest, NotFound, ProblemHttpResult>> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await invoiceService.DeleteAsync(id, cancellationToken);
        return result.ToDeleteResult();
    }
}