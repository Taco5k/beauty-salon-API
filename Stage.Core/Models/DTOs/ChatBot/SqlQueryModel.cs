namespace Stage.Core.Models.DTOs.ChatBot;

public class SqlQueryModel
{
    // The property names must now exactly match the keys instructed to Gemini
    public string SqlQuery { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty; 
}