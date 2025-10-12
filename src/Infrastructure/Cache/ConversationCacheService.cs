using AITools.Application.DTOs;
using AITools.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace AITools.Infrastructure.Cache;

internal sealed class ConversationCacheService(IDistributedCache cache) : IConversationCacheService
{
    public async Task<ConversationDto> GetOrCreateAsync(Guid conversationId)
    {
        var key = GetCacheKey(conversationId);
        var json = await cache.GetStringAsync(key);

        if (json == null)
            return new ConversationDto();

        var dto = JsonSerializer.Deserialize<ConversationDto>(json);
        return dto ?? new ConversationDto();
    }

    public async Task SaveAsync(Guid conversationId, ConversationDto conversation, double cost)
    {
        var key = GetCacheKey(conversationId);

        // Preserve existing total cost from cache (don't overwrite it)
        var existingConversation = await GetOrCreateAsync(conversationId);
        conversation.TotalCost = existingConversation.TotalCost;

        var json = JsonSerializer.Serialize(conversation);
        await cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromHours(1)
        });
    }

    public async Task AddCostAsync(Guid conversationId, double cost)
    {
        var conversation = await GetOrCreateAsync(conversationId);
        conversation.TotalCost += cost;

        var key = GetCacheKey(conversationId);
        var json = JsonSerializer.Serialize(conversation);
        await cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromHours(1)
        });
    }

    public async Task<double> GetTotalCostAsync(Guid conversationId)
    {
        var conversation = await GetOrCreateAsync(conversationId);
        return conversation.TotalCost;
    }

    public async Task ClearAsync(Guid conversationId)
    {
        var key = GetCacheKey(conversationId);
        await cache.RemoveAsync(key);
    }

    private static string GetCacheKey(Guid conversationId) => $"conversation:{conversationId}";
}