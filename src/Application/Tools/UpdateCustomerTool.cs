using AITools.Application.Model;
using AITools.Application.Model.Enums;
using AITools.Application.Services;
using System.ComponentModel;

namespace AITools.Application.Tools;

public class UpdateCustomerTool(ICustomerService customerService)
{
    public async Task<ToolResult> UpdateCustomerAsync(
        [Description("First Name")] string firstName,
        [Description("Last Name")] string lastName,
        [Description("Birth date in YYYY-MM-DD format")] string birthDate,
        [Description("Email Address")] string email,
        [Description("Phone Number")] string phone,
        [Description("Customer Id")] string customerId
    )
    {
        try
        {
            DateTime? parsedBirthDate = null;
            if (!string.IsNullOrEmpty(birthDate))
            {
                parsedBirthDate = DateTime.SpecifyKind(DateTime.Parse(birthDate), DateTimeKind.Utc);
            }

            var existingResult = await customerService.GetByIdAsync(customerId, default);

            if (existingResult.IsFailed)
            {
                return new ToolResult
                {
                    Message = $"Error: Customer with ID {customerId} does not exist.",
                    IntentType = IntentType.UpdateCustomer
                };
            }

            var existingCustomer = existingResult.Value;
            existingCustomer.FirstName = firstName;
            existingCustomer.LastName = lastName;
            existingCustomer.Email = email;
            existingCustomer.PhoneNumber = phone;
            existingCustomer.DateOfBirth = parsedBirthDate;

            var updateResult = await customerService.UpdateAsync(customerId, existingCustomer, default);

            if (updateResult.IsSuccess)
            {
                var message = $"Customer {updateResult.Value.DisplayName} updated successfully!\n";

                return new ToolResult
                {
                    Message = message,
                    Customer = updateResult.Value,
                    IntentType = IntentType.UpdateCustomer
                };
            }
            else
            {
                return new ToolResult
                {
                    Message = "Error updating Customer",
                    IntentType = IntentType.UpdateCustomer
                };
            }
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                Message = $"Error updating customer: {ex.Message}",
                IntentType = IntentType.UpdateCustomer
            };
        }
    }
}