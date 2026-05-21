using Microsoft.AspNetCore.Mvc;
using webhookBug.Models;
using webhookBug.Queue;

namespace webhookBug.Controllers;

[ApiController]
[Route("api/webhook")]
public class WebhookController : ControllerBase
{
    private readonly MessageQueue _queue;

    public WebhookController(MessageQueue queue)
    {
        _queue = queue;
    }

    [HttpPost]
    public IActionResult Receive([FromBody] List<JsonModelo> datos)
    {
        _queue.Enqueue(datos);
        return Ok(new { mensaje = "Recibido", total = datos.Count });
    }

    [HttpGet("status")]
    public IActionResult Status() => Ok(new { pendientes = _queue.Count });
}