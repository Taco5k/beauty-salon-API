using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs.ChatBot;

public class ConversationMessage : BaseEntity
{
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; }
    public string Role { get; set; } = string.Empty; // "user" or "assistant"
    public string Content { get; set; } = string.Empty;
    public string ExecutedQuery { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? DetailedDataJson { get; set; }
    
    public string? DataForChartJson { get; set; }
}
