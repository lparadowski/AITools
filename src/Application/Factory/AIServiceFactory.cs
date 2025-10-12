using AITools.Application.Interfaces;
using AITools.Application.Services.Claude;
using Anthropic.SDK.Constants;

namespace AITools.Application.Factory;

public interface IAIServiceFactory
{
    IAIService CreateAIService(string model);
}

public class AIServiceFactory(ClaudeSonnet45Service claudeSonnet45Service, ClaudeHaiku35Service claudeHaiku35Service) : IAIServiceFactory
{
    public IAIService CreateAIService(string model)
    {
        return model switch
        {
            AnthropicModels.Claude45Sonnet => claudeSonnet45Service,
            AnthropicModels.Claude35Haiku => claudeHaiku35Service,
            _ => throw new NotSupportedException($"Model '{model}' is not supported.")
        };
    }
}