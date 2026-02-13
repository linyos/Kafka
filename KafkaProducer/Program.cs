
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confluent.Kafka;
namespace KafkaProducer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            using (var producer = new ProducerBuilder<Null,string>(config).Build())
            {
                Console.WriteLine("Kafka Producer 已啟動。請輸入訊息 (輸入 'exit' 離開):");

                while (true)
                {
                    var message = Console.ReadLine();
                    if (message == "exit")
                    {
                        break;
                    }  
                    try
                    {
                        var result = await producer.ProduceAsync("test-topic", new Message<Null, string> { Value = message });
                        Console.WriteLine($"訊息已送出: {result.Value} (Partition: {result.Partition}, Offset: {result.Offset})");
                    }
                    catch (ProduceException<Null, string> ex)
                    {
                        Console.WriteLine($"訊息送出失敗: {ex.Error.Reason}");
                    }
                }
            }
        }

        
    }
}


