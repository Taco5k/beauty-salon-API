using System.Text.Json.Serialization;

namespace Stage.Core.Models.DTOs.ChatBot;

public class SummaryModel
{
    [JsonPropertyName("conclusion")]
    public string Conclusion { get; set; } = string.Empty;
        
    // Use string instead of decimal to handle edge cases
    [JsonPropertyName("dataPoint")]
    public string? DataPoint { get; set; }
        
    [JsonPropertyName("dataLabel")]
    public string? DataLabel { get; set; }
        
    // Helper to safely convert DataPoint to decimal
    public decimal? GetDataPointAsDecimal()
    {
        if (string.IsNullOrWhiteSpace(DataPoint))
            return null;
            
        // Handle common non-numeric values
        if (DataPoint.Equals("N/A", StringComparison.OrdinalIgnoreCase) || 
            DataPoint.Equals("null", StringComparison.OrdinalIgnoreCase))
            return null;
            
        if (decimal.TryParse(DataPoint, out var result))
            return result;
            
        return null;
    }
}
