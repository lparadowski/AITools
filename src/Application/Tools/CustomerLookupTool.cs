using AITools.Application.Model;
using AITools.Application.Model.Enums;
using AITools.Application.Services;
using System.ComponentModel;

namespace AITools.Application.Tools;

public class CustomerLookupTool(ICustomerService customerService)
{
    public async Task<ToolResult> FindCustomer(
        [Description("Customer's full name (e.g., 'John Smith')")] string customerName
    )
    {
        try
        {
            var result = await customerService.FindByNameAsync(customerName);

            if (result.IsFailed)
            {
                return new ToolResult
                {
                    Message = $"Error looking up customer: {result.Errors.First().Message}",
                    IntentType = IntentType.None
                };
            }

            var customer = result.Value;

            if (customer == null)
            {
                // Try to find similar names for suggestions
                var similarNames = await customerService.GetSimilarCustomerNamesAsync(customerName);

                var message = $"I couldn't find a customer named '{customerName}' in the system.";

                if (similarNames.Any())
                {
                    var suggestions = string.Join(", ", similarNames.Select(name => $"'{name}'"));
                    message += $" Did you mean: {suggestions}?";
                }
                else
                {
                    message += " Would you like me to create them first?";
                }

                return new ToolResult
                {
                    Message = message,
                    IntentType = IntentType.CustomerNotFound,
                    CustomerName = customerName
                };
            }

            return new ToolResult
            {
                Message = $"Found customer: {customer.DisplayName} ({customer.Email})",
                IntentType = IntentType.CustomerFound,
                CustomerName = customer.DisplayName,
                Customer = customer
            };
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                Message = $"Error looking up customer: {ex.Message}",
                IntentType = IntentType.None
            };
        }
    }
}