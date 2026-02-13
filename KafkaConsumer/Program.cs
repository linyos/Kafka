using Confluent.Kafka;
using System;
using System.Threading;

public class Program
{
    public static async Task Main(string[] args)
    {
        // 1. 設定 Consumer 資訊
        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "test-consumer-group", // 重要：同一個 Group 的 Consumer 會分擔讀取負載
            AutoOffsetReset = AutoOffsetReset.Earliest // 如果沒有紀錄，從最早的訊息開始讀
        };

        // 2. 建立 Consumer 實例
        using (var consumer = new ConsumerBuilder<Null, string>(config).Build())
        {
            // 3. 訂閱 Topic
            consumer.Subscribe("test-topic");

            Console.WriteLine("Kafka Consumer 已啟動，正在等待訊息...");

            CancellationTokenSource cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => {
                e.Cancel = true; // 防止行程直接終止
                cts.Cancel();
            };

            try
            {
                while (true)
                {
                    try
                    {
                        // 4. 讀取訊息 (Consume 是一個阻塞操作)
                        var cr = consumer.Consume(cts.Token);
                        Console.WriteLine($"接收到訊息: '{cr.Message.Value}' (來自 Partition {cr.Partition})");
                    }
                    catch (OperationCanceledException)
                    {
                        // 當按下 Ctrl+C 時會觸發，正常退出迴圈
                        break;
                    }
                    catch (ConsumeException e)
                    {
                        Console.WriteLine($"發生錯誤: {e.Error.Reason}");
                    }
                }
            }
            finally
            {
                // 5. 關閉 Consumer，確保 Offset 正確提交
                consumer.Close();
            }
        }
    }
}