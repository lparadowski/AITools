using AITools.Application.Model;
using AITools.Application.Model.Enums;
using AITools.Application.Services;
using System.ComponentModel;

namespace AITools.Application.Tools;

public class DeleteCustomerTool(ICustomerService customerService)
{
    public async Task<ToolResult> DeleteCustomerAsync(
        [Description("Customer Id")] string customerId
    )
    {
        try
        {
            var result = await customerService.DeleteAsync(customerId, default);

            if (result.IsSuccess)
            {
                return new ToolResult
                {
                    Message = "Customer deleted successfully!",
                    IntentType = IntentType.DeleteCustomer
                };
            }
            else
            {
                return new ToolResult
                {
                    Message = $"Error: Customer with ID {customerId} does not exist.",
                    IntentType = IntentType.DeleteCustomer
                };
            }
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                Message = $"Error deleting customer: {ex.Message}",
                IntentType = IntentType.DeleteCustomer
            };
        }
    }
}
