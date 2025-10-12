using AITools.Application.Model.Enums;

namespace AITools.Application.Model;

public class AIMessage
{
    public required string Text { get; set; }
    public Guid? ConversationId { get; set; }
    public string? CustomerId { get; set; }
    public DateTime? Timestamp { get; set; }
    public IntentType? IntentType { get; set; }
}