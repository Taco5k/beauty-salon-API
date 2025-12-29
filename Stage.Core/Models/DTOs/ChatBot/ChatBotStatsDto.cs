namespace Stage.Core.Models.DTOs.ChatBot;

public class ChatBotStatsDto
{
    public int TotalConversations { get; set; }
    public int TotalMessages { get; set; }
    public double AverageMessagesPerConversation { get; set; }
    public DateTime? LastActivity { get; set; }
}