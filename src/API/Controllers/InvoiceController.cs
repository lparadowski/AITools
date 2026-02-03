using AITools.API.Requests;
using AITools.API.Response;
using AITools.Application.Services;
using AITools.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AITools.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<InvoiceResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await invoiceService.GetAllAsync(cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        var response = result.Value.Select(i => new InvoiceResponse
        {
            Id = i.Id,
            ReferenceNumber = i.ReferenceNumber,
            Amount = i.Amount,
            Status = i.Status,
            DateOfEmission = i.DateOfEmission,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InvoiceResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        var result = await invoiceService.GetByIdAsync(id, cancellationToken);

        if (result.IsFailed)
        {
            return NotFound(result.Errors);
        }

        var response = new InvoiceResponse
        {
            Id = result.Value.Id,
            ReferenceNumber = result.Value.ReferenceNumber,
            Amount = result.Value.Amount,
            Status = result.Value.Status,
            DateOfEmission = result.Value.DateOfEmission,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> Create([FromBody] InvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = new Invoice
        {
            ReferenceNumber = request.ReferenceNumber,
            Amount = request.Amount,
            Status = request.Status,
            DateOfEmission = request.DateOfEmission
        };

        var result = await invoiceService.CreateAsync(invoice, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        var response = new InvoiceResponse
        {
            Id = result.Value.Id,
            ReferenceNumber = result.Value.ReferenceNumber,
            Amount = result.Value.Amount,
            Status = result.Value.Status,
            DateOfEmission = result.Value.DateOfEmission,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<InvoiceResponse>> Update(string id, [FromBody] InvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = new Invoice
        {
            ReferenceNumber = request.ReferenceNumber,
            Amount = request.Amount,
            Status = request.Status,
            DateOfEmission = request.DateOfEmission
        };

        var result = await invoiceService.UpdateAsync(id, invoice, cancellationToken);

        if (result.IsFailed)
        {
            return NotFound(result.Errors);
        }

        var response = new InvoiceResponse
        {
            Id = result.Value.Id,
            ReferenceNumber = result.Value.ReferenceNumber,
            Amount = result.Value.Amount,
            Status = result.Value.Status,
            DateOfEmission = result.Value.DateOfEmission,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var result = await invoiceService.DeleteAsync(id, cancellationToken);

        if (result.IsFailed)
        {
            return NotFound(result.Errors);
        }

        return NoContent();
    }
}