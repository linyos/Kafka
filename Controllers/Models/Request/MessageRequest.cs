using System.Text.Json.Serialization;

public record MessageRequest
{
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}