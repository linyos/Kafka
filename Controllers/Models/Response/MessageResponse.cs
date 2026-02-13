using System.Text.Json.Serialization;

public record MessageResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("partition")]
    public int? Partition { get; set; }
    
    [JsonPropertyName("offset")]
    public long? Offset { get; set; }
    
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }
}
