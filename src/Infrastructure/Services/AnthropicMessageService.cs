using AITools.Application.Interfaces;
using Anthropic.SDK;
using Anthropic.SDK.Messaging;

namespace AITools.Infrastructure.Services;

/// <summary>
/// Concrete implementation that delegates to the Anthropic SDK
/// </summary>
internal sealed class AnthropicMessageService : IAnthropicMessageService
{
    private readonly AnthropicClient _client;

    public AnthropicMessageService(AnthropicClient client)
    {
        _client = client;
    }

    public async Task<MessageResponse> GetClaudeMessageAsync(MessageParameters parameters)
    {
        return await _client.Messages.GetClaudeMessageAsync(parameters);
    }
}
