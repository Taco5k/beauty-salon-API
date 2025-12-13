namespace Stage.Core.Models.DTOs.ChatBot;

public class ChatResponse
{
    public string ResponseText { get; set; } = string.Empty;
    public object? DataForChart { get; set; }
}