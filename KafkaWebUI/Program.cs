using Confluent.Kafka;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 註冊 Kafka Producer 為 Singleton
builder.Services.AddSingleton<IProducer<Null, string>>(sp =>
{
    var config = new ProducerConfig
    {
        BootstrapServers = "localhost:9092",
        Acks = Acks.All,
        EnableIdempotence = true
    };
    return new ProducerBuilder<Null, string>(config).Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();

// API: 發送訊息到 Kafka
app.MapPost("/api/messages", async (MessageRequest request, IProducer<Null, string> producer) =>
{
    try
    {
        var result = await producer.ProduceAsync(
            request.Topic ?? "test-topic",
            new Message<Null, string> { Value = request.Message }
        );

        return Results.Ok(new MessageResponse
        {
            Success = true,
            Message = "訊息已成功發送",
            Partition = result.Partition.Value,
            Offset = result.Offset.Value,
            Topic = result.Topic
        });
    }
    catch (ProduceException<Null, string> ex)
    {
        return Results.BadRequest(new MessageResponse
        {
            Success = false,
            Message = $"發送失敗: {ex.Error.Reason}"
        });
    }
})
.WithName("SendMessage");

// API: 獲取可用的 topics (簡化版)
app.MapGet("/api/topics", () =>
{
    return Results.Ok(new[] { "test-topic" });
})
.WithName("GetTopics");

app.Run();

// Request/Response Models
record MessageRequest
{
    [JsonPropertyName("topic")]
    public string? Topic { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

record MessageResponse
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
