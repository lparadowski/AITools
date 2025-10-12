using AITools.Application.DTOs;

namespace AITools.Application.Interfaces;

public interface IConversationCacheService
{
    Task<ConversationDto> GetOrCreateAsync(Guid conversationId);

    Task SaveAsync(Guid conversationId, ConversationDto conversation, double cost);

    Task AddCostAsync(Guid conversationId, double cost);

    Task<double> GetTotalCostAsync(Guid conversationId);

    Task ClearAsync(Guid conversationId);
}