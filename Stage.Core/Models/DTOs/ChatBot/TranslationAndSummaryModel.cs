namespace Stage.Core.Models.DTOs.ChatBot;

public class TranslationAndSummaryModel
{
    public string Conclusion { get; set; } = string.Empty;
    public string DataPoint { get; set; } = "N/A";
    public string DataLabel { get; set; } = string.Empty;
    
    public decimal? GetDataPointAsDecimal()
    {
        if (string.IsNullOrWhiteSpace(DataPoint) || DataPoint == "N/A")
            return null;
            
        if (decimal.TryParse(DataPoint, out var result))
            return result;
            
        return null;
    }
}