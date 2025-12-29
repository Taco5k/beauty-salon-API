using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs.ChatBot;

public class Conversation : BaseEntity
{
    public string Title { get; set; }
    public int MessageCount { get; set; }
    public List<ConversationMessage> Messages { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;
    public Guid UserId { get; set; }  // Link to authenticated user
}