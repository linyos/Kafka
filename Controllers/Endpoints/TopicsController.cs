using Microsoft.AspNetCore.Mvc;

namespace KafkaWebUI.Controllers;

[ApiController]
[Route("api/topics")]
public class TopicsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetTopics()
    {
        return Ok(new[] { "test-topic", "orders", "payments", "notifications" });
    }
}
