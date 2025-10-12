using AITools.Application.Helpers;
using AITools.Application.Interfaces;
using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;

namespace AITools.Application.Services.Claude;

public class ClaudeSonnet45Service : ClaudeService, IAIService
{
    public ClaudeSonnet45Service(AnthropicClient anthropicClient, IServiceProvider serviceProvider, IConversationCacheService cache)
        : base(anthropicClient, serviceProvider, cache)
    {
    }

    public override string AnthropicModel => AnthropicModels.Claude45Sonnet;

    public override string SystemPrompt => PromptHelper.GetClaudeSonnet45Prompt();

    protected override double LogCacheUsage(MessageResponse response)
    {
        if (response.Usage != null)
        {
            // Claude Sonnet 4.5 pricing (as of August 2025): Input tokens: $3.00 per million tokens Output tokens: $15.00 per million tokens Cache creation: 25% more than base
            // input price = $3.75 per million tokens Cache read: 10% of base input price = $0.30 per million tokens
            var totalCost = (response.Usage.CacheCreationInputTokens) * 3.75 / 1_000_000 +
                           (response.Usage.CacheReadInputTokens) * 0.30 / 1_000_000 +
                           (response.Usage.InputTokens) * 3.0 / 1_000_000 +
                           (response.Usage.OutputTokens) * 15.0 / 1_000_000;

            return totalCost;
        }

        return 0;
    }
}