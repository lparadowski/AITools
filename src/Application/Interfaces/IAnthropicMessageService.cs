using Anthropic.SDK.Messaging;

namespace AITools.Application.Interfaces;

/// <summary>
/// Wrapper interface for Anthropic SDK to enable unit testing
/// </summary>
public interface IAnthropicMessageService
{
    Task<MessageResponse> GetClaudeMessageAsync(MessageParameters parameters);
}
