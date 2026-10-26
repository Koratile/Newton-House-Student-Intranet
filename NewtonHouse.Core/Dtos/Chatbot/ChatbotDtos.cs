using System.Text.Json.Serialization;

namespace NewtonHouse.Core.Dtos.Chatbot;

public class ChatbotRequestDto
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public class ChatbotResponseDto
{
    [JsonPropertyName("reply")]
    public string Reply { get; set; } = string.Empty;

    [JsonPropertyName("suggestedRoute")]
    public string? SuggestedRoute { get; set; }

    [JsonPropertyName("actionLabel")]
    public string? ActionLabel { get; set; }
}