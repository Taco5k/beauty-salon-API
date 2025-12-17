using System.Text.Json.Serialization;

namespace Stage.Core.Models.DTOs.ChatBot;

public class SqlQueryModel
{
    [JsonPropertyName("sqlQuery")]
    public string SqlQuery { get; set; } = string.Empty;
        
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}