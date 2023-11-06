using Microsoft.AspNetCore.Mvc;
using UserPortal.Infrastructure.Services;

namespace UserPortal.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly AIChatbotService _chatbotService;
    private readonly ILogger<ChatbotController> _logger;

    public ChatbotController(
        AIChatbotService chatbotService,
        ILogger<ChatbotController> logger)
    {
        _chatbotService = chatbotService;
        _logger = logger;
    }

    [HttpPost("message")]
    public async Task<ActionResult<object>> ProcessMessage(
        [FromBody] ChatMessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message cannot be empty" });
        }

        try
        {
            var response = await _chatbotService.ProcessChatMessage(
                request.Message,
                request.ConversationHistory);

            return Ok(new { response });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");
            return StatusCode(500, new { error = "An error occurred processing your message" });
        }
    }
}

public record ChatMessageRequest(string Message, List<string>? ConversationHistory);
