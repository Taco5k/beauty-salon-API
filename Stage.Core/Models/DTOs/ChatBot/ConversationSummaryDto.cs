namespace Stage.Core.Models.DTOs.ChatBot;

public class ConversationSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int MessageCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastMessageAt { get; set; }
    public string LatestMessage { get; set; }
}

/// <summary>
/// Detailed conversation with full message history
/// </summary>
public class ConversationDetailDto : ConversationSummaryDto
{
    public List<MessageDto> Messages { get; set; } = new();
}