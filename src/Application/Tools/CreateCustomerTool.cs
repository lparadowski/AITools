using AITools.Application.Model;
using AITools.Application.Services;
using AITools.Domain.Entities;
using System.ComponentModel;

namespace AITools.Application.Tools;

public class CreateCustomerTool(ICustomerService customerService)
{
    public async Task<ToolResult> CreateCustomerAsync(
        [Description("First Name")] string firstName,
        [Description("Last Name")] string lastName,
        [Description("Birth date in YYYY-MM-DD format")] string birthDate,
        [Description("Email Address")] string email,
        [Description("Phone Number")] string phone
    )
    {
        try
        {
            DateTime? parsedBirthDate = null;
            if (!string.IsNullOrEmpty(birthDate))
            {
                parsedBirthDate = DateTime.SpecifyKind(DateTime.Parse(birthDate), DateTimeKind.Utc);
            }

            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone,
                DateOfBirth = parsedBirthDate
            };

            var resultCustomer = await customerService.CreateAsync(customer, default);

            if (resultCustomer.IsSuccess)
            {
                var message = $"Customer {customer.FirstName} {customer.LastName} created successfully!\n";

                return new ToolResult
                {
                    Message = message,
                    Customer = resultCustomer.Value,
                    IntentType = Model.Enums.IntentType.CreateCustomer
                };
            }
            else
            {
                return new ToolResult
                {
                    Message = "Error creating Customer",
                    IntentType = Model.Enums.IntentType.CreateCustomer
                };
            }
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                Message = $"Error creating customer: {ex.Message}",
                IntentType = Model.Enums.IntentType.CreateCustomer
            };
        }
    }
}