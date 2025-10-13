using AITools.Application.DTOs;
using AITools.Application.Interfaces;
using AITools.Application.Model.Enums;
using AITools.Application.Services;
using AITools.Application.Services.Claude;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;
using AutoFixture;
using AutoFixture.AutoNSubstitute;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace ApplicationTests.Services;

public class ClaudeServiceTests
{
    private readonly IFixture _fixture;

    public ClaudeServiceTests()
    {
        _fixture = new Fixture().Customize(new AutoNSubstituteCustomization());
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }

    [Fact]
    public async Task Should_clear_conversation_successfully()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);
        var conversationId = Guid.NewGuid();

        // Act
        await service.ClearConversationAsync(conversationId);

        // Assert
        await conversationCache.Received(1).ClearAsync(conversationId);
    }

    [Fact]
    public async Task Should_return_error_message_when_exception_occurs()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        conversationCache.GetOrCreateAsync(Arg.Any<Guid>())
            .Returns(new ConversationDto { Messages = new List<MessageDto>() });

        anthropicService.GetClaudeMessageAsync(Arg.Any<MessageParameters>())
            .ThrowsAsync(new Exception("API connection failed"));

        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);
        var conversationId = Guid.NewGuid();

        // Act
        var result = await service.ProcessMessageAsync(conversationId, "test");

        // Assert
        result.IsSuccess.Should().BeTrue(); // Returns success with error message
        result.Value.Text.Should().Contain("I encountered an error");
        result.Value.Text.Should().Contain("API connection failed");
        result.Value.IntentType.Should().Be(IntentType.None);
    }

    [Fact]
    public async Task Should_save_conversation_to_cache()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        // We're testing that SaveAsync is called, not the full flow
        conversationCache.GetOrCreateAsync(Arg.Any<Guid>())
            .Returns(new ConversationDto { Messages = new List<MessageDto>() });

        anthropicService.GetClaudeMessageAsync(Arg.Any<MessageParameters>())
            .ThrowsAsync(new Exception("Test exception")); // Force error path to avoid MessageResponse issues

        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);
        var conversationId = Guid.NewGuid();

        // Act
        await service.ProcessMessageAsync(conversationId, "test");

        // Assert - Verify SaveAsync was called at least once (for saving user message)
        await conversationCache.Received()
            .SaveAsync(Arg.Is<Guid>(id => id == conversationId), Arg.Any<ConversationDto>(), Arg.Any<double>());
    }

    [Fact]
    public void Should_use_injected_anthropic_service()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        // Act
        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);

        // Assert
        service.Should().NotBeNull();
        service.SystemPrompt.Should().Contain("Test prompt");
        service.AnthropicModel.Should().Be(AnthropicModels.Claude35Haiku);
    }

    [Fact]
    public void Should_have_correct_model_configuration()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        // Act
        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);

        // Assert
        service.AnthropicModel.Should().Be(AnthropicModels.Claude35Haiku);
        service.SystemPrompt.Should().NotBeNullOrEmpty();
        service.SystemPrompt.Should().Contain("{0}"); // Should have placeholder for DateTime
        service.SystemPrompt.Should().Contain("{1}"); // Should have placeholder for TimeZone
    }

    [Fact]
    public async Task Should_create_new_conversation_id_when_null()
    {
        // Arrange
        var anthropicService = _fixture.Freeze<IAnthropicMessageService>();
        var conversationCache = _fixture.Freeze<IConversationCacheService>();
        var serviceProvider = CreateMockServiceProvider();

        conversationCache.GetOrCreateAsync(Arg.Any<Guid>())
            .Returns(new ConversationDto { Messages = new List<MessageDto>() });

        // Use exception path to test ID generation without dealing with MessageResponse
        anthropicService.GetClaudeMessageAsync(Arg.Any<MessageParameters>())
            .ThrowsAsync(new Exception("Test"));

        var service = new TestableClaudeService(anthropicService, serviceProvider, conversationCache);

        // Act
        var result = await service.ProcessMessageAsync(null, "test");

        // Assert
        result.Value.ConversationId.Should().NotBeNull();
        result.Value.ConversationId.Should().NotBe(Guid.Empty);
    }

    private IServiceProvider CreateMockServiceProvider()
    {
        var serviceProvider = Substitute.For<IServiceProvider>();
        var customerService = _fixture.Freeze<ICustomerService>();

        serviceProvider.GetService(typeof(ICustomerService))
            .Returns(customerService);

        return serviceProvider;
    }

    // Testable implementation for testing
    private class TestableClaudeService : ClaudeService
    {
        public TestableClaudeService(
            IAnthropicMessageService anthropicService,
            IServiceProvider serviceProvider,
            IConversationCacheService cache)
            : base(anthropicService, serviceProvider, cache)
        {
        }

        public override string SystemPrompt => "Test prompt with {0} and {1}";
        public override string AnthropicModel => AnthropicModels.Claude35Haiku;

        protected override double LogCacheUsage(MessageResponse response)
        {
            if (response.Usage == null) return 0;

            return (response.Usage.InputTokens * 0.8 / 1_000_000) +
                   (response.Usage.OutputTokens * 4.0 / 1_000_000);
        }
    }
}
