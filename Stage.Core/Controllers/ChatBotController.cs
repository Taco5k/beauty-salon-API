using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs.ChatBot;

namespace Stage.Core.Controllers;


public class ChatBotController : BaseController
{
    private readonly DataChatService _chatService;

    public ChatBotController(DataChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost("Prompt")]
    public async Task<ActionResult> Ask(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserQuery))
        {
            return BadRequest("User query cannot be empty.");
        }

        var response = await _chatService.GetStatisticsResponse(request.UserQuery);
        
        return Ok(response);
    }
}