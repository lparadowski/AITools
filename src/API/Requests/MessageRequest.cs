using AITools.API.Requests.Enums;

namespace AITools.API.Requests;

public class MessageRequest
{
    public required string Message { get; set; }
    public Guid? ConversationId { get; set; }
    public AIModel AIModel { get; set; }
}