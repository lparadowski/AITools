using AITools.API.Response.Enum;
using AITools.Application.Model.Enums;

namespace AITools.API.Response;

public class MessageResponse
{
    public required string ConversationId { get; set; }
    public string? Text { get; set; }
    public DateTime? Timestamp { get; set; }

    //Used to navigate to customer details page in the UI
    public string? CustomerId { get; set; }

    public IntentTypeResponse IntentType { get; set; } = IntentTypeResponse.None;
}