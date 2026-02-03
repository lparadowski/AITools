namespace AITools.API.Requests;

public class InvoiceRequest
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Status { get; set; }
    public DateTime EmissionDate { get; set; }
}