using AITools.Application.Helpers;
using AITools.Application.Interfaces;
using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;

namespace AITools.Application.Services.Claude;

public class ClaudeHaiku35Service : ClaudeService, IAIService
{
    public ClaudeHaiku35Service(AnthropicClient anthropicClient, IServiceProvider serviceProvider, IConversationCacheService cache)
        : base(anthropicClient, serviceProvider, cache)
    {
    }

    public override string AnthropicModel => AnthropicModels.Claude35Haiku;

    public override string SystemPrompt => PromptHelper.GetClaudeHaiku35Prompt();

    protected override double LogCacheUsage(MessageResponse response)
    {
        if (response.Usage != null)
        {
            // Claude 3.5 Haiku pricing (as of August 2025): Input tokens: $0.80 per million tokens Output tokens: $4.00 per million tokens Cache creation: 25% more than base input
            // price = $1.00 per million tokens Cache read: 10% of base input price = $0.08 per million tokens
            var totalCost = (response.Usage.CacheCreationInputTokens) * 1.0 / 1_000_000 +
                           (response.Usage.CacheReadInputTokens) * 0.08 / 1_000_000 +
                           (response.Usage.InputTokens) * 0.8 / 1_000_000 +
                           (response.Usage.OutputTokens) * 4.0 / 1_000_000;

            return totalCost;
        }

        return 0;
    }
}