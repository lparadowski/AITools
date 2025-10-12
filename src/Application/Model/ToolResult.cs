using AITools.Application.Model.Enums;
using AITools.Domain.Entities;

namespace AITools.Application.Model;

public class ToolResult
{
    public required string Message { get; set; }
    public IntentType IntentType { get; set; } = IntentType.None;
    public string? CustomerName { get; set; }
    public Customer? Customer { get; set; }
}