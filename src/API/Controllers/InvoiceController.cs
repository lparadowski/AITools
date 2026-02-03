using AITools.API.Requests;
using AITools.API.Response;
using AITools.Application.Interfaces;
using AITools.Domain.Entities;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace AITools.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceResponse>>> GetAll()
    {
        var invoices = await _invoiceService.GetAllAsync();
        var response = invoices.Adapt<IEnumerable<InvoiceResponse>>();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InvoiceResponse>> GetById(string id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);
        if (invoice == null)
        {
            return NotFound();
        }

        var response = invoice.Adapt<InvoiceResponse>();
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> Create([FromBody] InvoiceRequest request)
    {
        var invoice = request.Adapt<Invoice>();
        var createdInvoice = await _invoiceService.CreateAsync(invoice);
        var response = createdInvoice.Adapt<InvoiceResponse>();
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<InvoiceResponse>> Update(string id, [FromBody] InvoiceRequest request)
    {
        var invoice = request.Adapt<Invoice>();
        var updatedInvoice = await _invoiceService.UpdateAsync(id, invoice);
        if (updatedInvoice == null)
        {
            return NotFound();
        }

        var response = updatedInvoice.Adapt<InvoiceResponse>();
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var result = await _invoiceService.DeleteAsync(id);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}