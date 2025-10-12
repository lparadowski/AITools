using AITools.API.Requests.Enums;
using Anthropic.SDK.Constants;

namespace AITools.API.Extensions;

public static class AIModelExtensions
{
    public static string ToAIModel(this AIModel model)
    {
        return model switch
        {
            AIModel.ClaudeSonnet45 => AnthropicModels.Claude45Sonnet,
            AIModel.ClaudeHaiku35 => AnthropicModels.Claude35Haiku,
            _ => throw new ArgumentOutOfRangeException(nameof(model), $"Unsupported AI model: {model}")
        };
    }
}