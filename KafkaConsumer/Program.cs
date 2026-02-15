using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

public class Program
{
    public static async Task Main(string[] args)
    {
        // 設定 Serilog - 使用絕對路徑確保日誌寫入固定位置
        var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "kafka-consumer-.log");
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File(
                path: logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        try
        {
            Log.Information("Kafka Consumer 服務正在啟動...");

            var host = Host.CreateDefaultBuilder(args)
                .UseWindowsService(options =>
                {
                    options.ServiceName = "Kafka Consumer Service";
                })
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddHostedService<KafkaConsumerService>();
                })
                .UseSerilog()
                .Build();

            await host.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "服務啟動失敗");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}

public class KafkaConsumerService : BackgroundService
{
    private readonly ILogger<KafkaConsumerService> _logger;
    private readonly IConfiguration _configuration;

    public KafkaConsumerService(
        ILogger<KafkaConsumerService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Kafka Consumer 服務已啟動");

        // 從設定檔讀取 Kafka 配置
        var config = new ConsumerConfig
        {
            BootstrapServers = _configuration.GetValue<string>("Kafka:BootstrapServers") ?? "localhost:9092",
            GroupId = _configuration.GetValue<string>("Kafka:GroupId") ?? "test-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var topic = _configuration.GetValue<string>("Kafka:Topic") ?? "test-topic";

        using (var consumer = new ConsumerBuilder<Null, string>(config).Build())
        {
            consumer.Subscribe(topic);
            _logger.LogInformation($"已訂閱 Topic: {topic}");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = consumer.Consume(TimeSpan.FromSeconds(1));

                        if (consumeResult != null)
                        {
                            var message = consumeResult.Message.Value;
                            var partition = consumeResult.Partition.Value;
                            var offset = consumeResult.Offset.Value;
                            var timestamp = consumeResult.Message.Timestamp.UtcDateTime;

                            _logger.LogInformation(
                                "接收到訊息: '{Message}' | Partition: {Partition} | Offset: {Offset} | Timestamp: {Timestamp}",
                                message, partition, offset, timestamp);
                        }
                    }
                    catch (ConsumeException e)
                    {
                        _logger.LogError(e, "消費訊息時發生錯誤: {ErrorReason}", e.Error.Reason);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kafka Consumer 發生嚴重錯誤");
                throw;
            }
            finally
            {
                consumer.Close();
                _logger.LogInformation("Kafka Consumer 已關閉");
            }
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Kafka Consumer 服務正在停止...");
        return base.StopAsync(cancellationToken);
    }
}