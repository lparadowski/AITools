using AITools.Domain.Enums;

namespace AITools.API.Requests;

public class InvoiceRequest
{
    public string? Id { get; set; }

    public required string ReferenceNumber { get; set; }
    public required decimal Amount { get; set; }
    public required InvoiceStatus Status { get; set; }
    public required DateTime DateOfEmission { get; set; }
}