using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

public class ChatBotController : BaseController
{
    private readonly DataChatService _chatService;

    public ChatBotController(DataChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost("Prompt")]
    public async Task<ActionResult<ChatResponse>> Ask([FromBody] UserRequest request)
    {
        var userId = CurId;
        
       
        
        var response = await _chatService.GetStatisticsResponse(
            request.UserQuery, 
            userId,
            request.ConversationId
        );
        
        return Ok(response);
    }

    [HttpGet("Conversations")]
    public async Task<ActionResult<List<ConversationSummaryDto>>> GetConversations([FromQuery] ConversationFilter filter)
    {
        var userId = CurId;
        var conversations = await _chatService.GetUserConversationsAsync(userId, filter);
        return Ok(conversations);
    }

    [HttpGet("Conversations/{conversationId}")]
    public async Task<ActionResult<ConversationDetailDto>> GetConversation(Guid conversationId)
    {
        var userId = CurId;
        var conversation = await _chatService.GetConversationDetailAsync(conversationId, userId);
        return Ok(conversation);
    }

    [HttpDelete("Conversations/{conversationId}")]
    public async Task<ActionResult> DeleteConversation(Guid conversationId)
    {
        var userId = CurId;
        await _chatService.DeleteConversationAsync(conversationId, userId);
        return NoContent();
    }

    [HttpPut("Conversations/{conversationId}/Title")]
    public async Task<ActionResult> UpdateConversationTitle(Guid conversationId, [FromBody] UpdateTitleRequest request)
    {
        var userId = CurId;
        await _chatService.UpdateConversationTitleAsync(conversationId, userId, request.Title);
        return Ok(new { message = "Title updated successfully." });
    }

    [HttpGet("Stats")]
    public async Task<ActionResult<ChatBotStatsDto>> GetStats()
    {
        var userId = CurId;
        var stats = await _chatService.GetUserStatsAsync(userId);
        return Ok(stats);
    }
}

