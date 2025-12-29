namespace Stage.Core.Models.DTOs.ChatBot;

public class MessageDto
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? ExecutedQuery { get; set; }
}