using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using AITools.Domain.Enums;

namespace AITools.Domain.Entities;

public class Invoice
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string ReferenceNumber { get; set; }
    public required decimal Amount { get; set; }
    public required InvoiceStatus Status { get; set; }
    public required DateTime DateOfEmission { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}