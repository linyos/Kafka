using Confluent.Kafka;
using Microsoft.AspNetCore.Mvc;

namespace KafkaWebUI.Controllers;

[ApiController]
[Route("api/messages")]
public class MessageController : ControllerBase
{
    private readonly IProducer<Null, string> _producer;

    public MessageController(IProducer<Null, string> producer)
    {
        _producer = producer;
    }


    [HttpPost]
    public async Task<IActionResult> SendMessage(MessageRequest request)
    {
        try
        {
            var result = await _producer.ProduceAsync(
                request.Topic ?? "test-topic",
                new Message<Null, string> { Value = request.Message }
            );

            return Ok(new MessageResponse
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
            return BadRequest(new MessageResponse
            {
                Success = false,
                Message = $"發送失敗: {ex.Error.Reason}"
            });
        }
    }

}