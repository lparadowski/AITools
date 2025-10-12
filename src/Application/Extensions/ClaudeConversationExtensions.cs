using AITools.Application.DTOs;
using Anthropic.SDK.Messaging;

namespace AITools.Application.Extensions;

public static class ClaudeConversationExtensions
{
    public static List<Message> ToClaudeMessages(this ConversationDto dto)
    {
        var messages = new List<Message>();
        foreach (var msgDto in dto.Messages)
        {
            if (msgDto.Role.Equals("User", StringComparison.OrdinalIgnoreCase))
                messages.Add(new Message(RoleType.User, msgDto.Content));
            else if (msgDto.Role.Equals("Assistant", StringComparison.OrdinalIgnoreCase))
                messages.Add(new Message(RoleType.Assistant, msgDto.Content));
            // Note: System messages are handled separately in Claude
        }
        return messages;
    }

    public static ConversationDto ToConversationDto(this List<Message> messages)
    {
        var dto = new ConversationDto();
        foreach (var msg in messages)
        {
            string content;
            var firstContent = msg.Content?.FirstOrDefault();

            if (firstContent == null)
            {
                content = "";
            }
            else if (firstContent is TextContent textContent)
            {
                // For text content, just get the text
                content = textContent.Text ?? "";
            }
            else if (firstContent is ToolResultContent toolResultContent)
            {
                // For tool results, extract the text from the nested Content
                var toolResultText = toolResultContent.Content?.FirstOrDefault() as TextContent;
                content = toolResultText?.Text ?? "";
            }
            else
            {
                // For other content types, fall back to ToString
                content = firstContent.ToString() ?? "";
            }

            dto.Messages.Add(new MessageDto
            {
                Role = msg.Role.ToString(),
                Content = content
            });
        }
        return dto;
    }
}