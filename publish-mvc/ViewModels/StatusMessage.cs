using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace NewtonHouse.ViewModels;

public enum StatusMessageType
{
    Success,
    Info,
    Warning,
    Danger
}

public static class StatusMessageExtensions
{
    public const string MessageKey = "StatusMessage";
    public const string TypeKey = "StatusType";

    public static void SetStatus(this ITempDataDictionary tempData, string message, StatusMessageType type = StatusMessageType.Success)
    {
        tempData[MessageKey] = message;
        tempData[TypeKey] = type.ToString();
    }
}

public class EmptyStateViewModel
{
    public string Title { get; set; } = "Nothing here yet";
    public string Message { get; set; } = string.Empty;
    public string Icon { get; set; } = "inbox";
    public string? ActionText { get; set; }
    public string? ActionUrl { get; set; }
}
