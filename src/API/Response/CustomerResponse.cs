namespace ClaudeTools.API.Response;

public class CustomerResponse
{
    public string? Id { get; set; }

    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }
}