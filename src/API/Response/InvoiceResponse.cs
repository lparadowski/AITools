using AITools.Domain.Enums;

namespace AITools.API.Response;

public class InvoiceResponse
{
    public string? Id { get; set; }

    public required string ReferenceNumber { get; set; }
    public required decimal Amount { get; set; }
    public required InvoiceStatus Status { get; set; }
    public required DateTime DateOfEmission { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}