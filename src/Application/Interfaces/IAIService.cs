using AITools.Application.Model;
using FluentResults;

namespace AITools.Application.Interfaces;

public interface IAIService
{
    Task<Result<AIMessage>> ProcessMessageAsync(Guid? conversationId, string message);

    Task ClearConversationAsync(Guid conversationId);
}