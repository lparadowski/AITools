using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AITools.Domain.Entities;

public class Customer
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }
    public string DisplayName => $"{FirstName} {LastName}";
}