using AITools.Application.Extensions;
using AITools.Application.Interfaces;
using AITools.Application.Model;
using AITools.Application.Model.Enums;
using AITools.Application.Tools;
using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using FluentResults;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace AITools.Application.Services.Claude;

public abstract class ClaudeService(AnthropicClient anthropicClient, IServiceProvider serviceProvider, IConversationCacheService conversationCache) : IAIService
{
    public abstract string SystemPrompt { get; }
    public abstract string AnthropicModel { get; }

    protected abstract double LogCacheUsage(MessageResponse response);

    private List<Anthropic.SDK.Common.Tool>? _tools;

    protected virtual List<Anthropic.SDK.Common.Tool> GetTools()
    {
        if (_tools == null)
        {
            var customerService = serviceProvider.GetRequiredService<ICustomerService>();

            var createCustomerTool = new CreateCustomerTool(customerService);
            var customerLookupTool = new CustomerLookupTool(customerService);
            var updateLookupTool = new UpdateCustomerTool(customerService);
            var deleteCustomerTool = new DeleteCustomerTool(customerService);

            _tools = new List<Anthropic.SDK.Common.Tool>
                {
                // Customer lookup function
                    Anthropic.SDK.Common.Tool.FromFunc(
                        "FindCustomer",
                        async (string customerName) =>
                        {
                            var result = await customerLookupTool.FindCustomer(customerName);
                            return JsonSerializer.Serialize(result);
                        },
                        "Looks up a customer by their full name to verify they exist and get their ID"
                    ),

                    Anthropic.SDK.Common.Tool.FromFunc(
                        "UpdateCustomer",
                        async (string firstName, string lastName, string birthDate, string email, string phone, string customerId) =>
                        {
                            var result = await updateLookupTool.UpdateCustomerAsync(firstName, lastName, birthDate, email, phone, customerId);
                            return JsonSerializer.Serialize(result);
                        },
                        "Updates a customer's information. CRITICAL: The customerId parameter MUST be extracted from the Customer.Id field in the most recent FindCustomer tool result saved in the conversation history."
                    ),

                    // Create Customer Tool
                    Anthropic.SDK.Common.Tool.FromFunc(
                        "CreateCustomer",
                        async (string firstName, string lastName, string birthDate, string email, string phone) =>
                        {
                             var result = await createCustomerTool.CreateCustomerAsync(firstName, lastName, birthDate, email, phone);
                            return JsonSerializer.Serialize(result);
                        },
                        "Creates a new customer"
                    ),

                    // Delete Customer Tool
                    Anthropic.SDK.Common.Tool.FromFunc(
                        "DeleteCustomer",
                        async (string customerId) =>
                        {
                            var result = await deleteCustomerTool.DeleteCustomerAsync(customerId);
                            return JsonSerializer.Serialize(result);
                        },
                        "Deletes a customer. CRITICAL: The customerId parameter MUST be extracted from the Customer.Id field in the most recent FindCustomer tool result saved in the conversation history."
                    )
                };
        }

        return _tools;
    }

    public virtual async Task<Result<AIMessage>> ProcessMessageAsync(Guid? conversationId, string message)
    {
        if (conversationId is null)
        {
            conversationId = Guid.NewGuid();
        }

        var conversation = await GetOrCreateConversationAsync(conversationId.Value);
        conversation.Add(new Message(RoleType.User, message));

        ApplyCachingToConversation(conversation);

        await SaveConversationAsync(conversationId.Value, conversation, 0);

        try
        {
            double totalCost = 0;
            var tools = GetTools();

            var parameters = new MessageParameters()
            {
                Messages = conversation,
                MaxTokens = 2000,
                Model = AnthropicModel,
                Stream = false,
                Temperature = 0.7m,
                Tools = tools,
                System = new List<SystemMessage>
                    {
                // Cache the system prompt
                        new SystemMessage(string.Format(SystemPrompt, DateTime.Now, TimeZoneInfo.Local.DisplayName))
                        {
                            CacheControl = new CacheControl() { Type = CacheControlType.ephemeral }
                        }
                    },
            };

            var response = await anthropicClient.Messages.GetClaudeMessageAsync(parameters);

            var price = LogCacheUsage(response);
            await AddCostToConversationAsync(conversationId.Value, price);

            // Handle tool calls
            conversation.Add(response.Message);
            await SaveConversationAsync(conversationId.Value, conversation, price);

            if (response.ToolCalls.Any())
            {
                // Process tool calls and check if any are final actions
                ToolResult finalResult = null!;

                foreach (var toolCall in response.ToolCalls)
                {
                    var toolResultJson = await toolCall.InvokeAsync<string>();
                    conversation.Add(new Message(toolCall, toolResultJson));

                    var toolResult = JsonSerializer.Deserialize<ToolResult>(toolResultJson);

                    if (toolResult == null)
                    {
                        continue;
                    }

                    // Check if this is a final action
                    if (toolResult.IntentType == IntentType.CreateCustomer ||
                        toolResult.IntentType == IntentType.UpdateCustomer ||
                        toolResult.IntentType == IntentType.DeleteCustomer)
                    {
                        finalResult = toolResult;
                    }
                }

                // If we have a final action, return immediately
                if (finalResult != null)
                {
                    totalCost = await GetConversationTotalCostAsync(conversationId.Value);
                    var finalMessage = $"{finalResult.Message}\n\n💰 Total conversation cost: ${totalCost:F6}";

                    return Result.Ok(new AIMessage
                    {
                        Text = finalMessage,
                        ConversationId = null,
                        IntentType = finalResult.IntentType,
                        CustomerId = finalResult.Customer?.Id,
                        Timestamp = DateTime.UtcNow
                    });
                }

                // For intermediate actions (CustomerFound/CustomerNotFound), get Claude's follow-up response
                await SaveConversationAsync(conversationId.Value, conversation, 0);

                var followUpParameters = new MessageParameters()
                {
                    Messages = conversation,
                    MaxTokens = 2000,
                    Model = AnthropicModel,
                    Stream = false,
                    Temperature = 0.7m,
                    Tools = GetTools(),
                    System = new List<SystemMessage>
                    {
                        new SystemMessage(string.Format(SystemPrompt, DateTime.Now, TimeZoneInfo.Local.DisplayName))
                        {
                            CacheControl = new CacheControl() { Type = CacheControlType.ephemeral }
                        }
                    },
                };

                var followUpResponse = await anthropicClient.Messages.GetClaudeMessageAsync(followUpParameters);
                var followUpPrice = LogCacheUsage(followUpResponse);
                await AddCostToConversationAsync(conversationId.Value, followUpPrice);

                conversation.Add(followUpResponse.Message);
                await SaveConversationAsync(conversationId.Value, conversation, followUpPrice);

                totalCost = await GetConversationTotalCostAsync(conversationId.Value);
                var aiResponse = $"{followUpResponse.Message}\n\n💰 Total conversation cost: ${totalCost:F6}";

                return Result.Ok(new AIMessage
                {
                    Text = aiResponse,
                    ConversationId = conversationId,
                    IntentType = IntentType.None,
                    Timestamp = DateTime.UtcNow
                });
            }

            var cost = await GetConversationTotalCostAsync(conversationId.Value);
            var normalResponse = $"{response.Message}\n\n💰 Total conversation cost: ${cost:F6}";

            return new AIMessage
            {
                Text = normalResponse,
                ConversationId = conversationId,
                IntentType = IntentType.None,
                Timestamp = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            return new AIMessage
            {
                Text = $"I encountered an error: {ex.Message}",
                ConversationId = conversationId,
                IntentType = IntentType.None,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    public virtual async Task ClearConversationAsync(Guid conversationId)
    {
        await conversationCache.ClearAsync(conversationId);
    }

    protected virtual async Task<List<Message>> GetOrCreateConversationAsync(Guid conversationId)
    {
        var conversationDto = await conversationCache.GetOrCreateAsync(conversationId);
        return conversationDto.ToClaudeMessages();
    }

    protected virtual async Task SaveConversationAsync(Guid conversationId, List<Message> conversation, double price)
    {
        var conversationDto = conversation.ToConversationDto();
        await conversationCache.SaveAsync(conversationId, conversationDto, price);
    }

    protected virtual async Task AddCostToConversationAsync(Guid conversationId, double cost)
    {
        await conversationCache.AddCostAsync(conversationId, cost);
    }

    protected virtual async Task<double> GetConversationTotalCostAsync(Guid conversationId)
    {
        return await conversationCache.GetTotalCostAsync(conversationId);
    }

    protected virtual void ApplyCachingToConversation(List<Message> conversation)
    {
        // Only cache if we have a substantial conversation (5+ messages)
        if (conversation.Count <= 5) return;

        // Cache the message that's 3 from the end (keeping recent ones flexible)
        var messageToCacheIndex = conversation.Count - 4;

        if (messageToCacheIndex > 0 && messageToCacheIndex < conversation.Count)
        {
            var messageToCache = conversation[messageToCacheIndex];

            // Only cache if it doesn't already have cache control
            if (messageToCache.Content?.Any() == true)
            {
                var firstContent = messageToCache.Content.First();
                if (firstContent is TextContent textContent && textContent.CacheControl == null)
                {
                    textContent.CacheControl = new CacheControl() { Type = CacheControlType.ephemeral };
                }
            }
        }
    }
}