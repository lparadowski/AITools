namespace AITools.Application.DTOs
{
    //The purpose of this DTO is to represent a message in a conversation, typically used in chat applications or AI interactions.
    //This is designed to be LLM agnostic. It can represent messages for various roles such as user, assistant, or system regardless of provider.
    public class ConversationDto
    {
        public List<MessageDto> Messages { get; set; } = new();
        public double TotalCost { get; set; } = 0;
    }
}