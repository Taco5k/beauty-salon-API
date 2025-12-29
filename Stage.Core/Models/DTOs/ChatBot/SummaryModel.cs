using System.Text.Json.Serialization;

namespace Stage.Core.Models.DTOs.ChatBot;

public class SummaryModel
{
    [JsonPropertyName("conclusion")]
    public string Conclusion { get; set; } = string.Empty;
        
    [JsonPropertyName("dataPoint")]
    public string? DataPoint { get; set; }
        
    [JsonPropertyName("dataLabel")]
    public string? DataLabel { get; set; }
        
    public decimal? GetDataPointAsDecimal()
    {
        if (string.IsNullOrWhiteSpace(DataPoint))
            return null;
            
        if (DataPoint.Equals("N/A", StringComparison.OrdinalIgnoreCase) || 
            DataPoint.Equals("null", StringComparison.OrdinalIgnoreCase))
            return null;
            
        if (decimal.TryParse(DataPoint, out var result))
            return result;
            
        return null;
    }
}

