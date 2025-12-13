namespace Stage.Core.Models.DTOs.ChatBot;

public class SummaryModel
{
    public string Conclusion { get; set; } = string.Empty;
    public decimal? DataPoint { get; set; }
    public string? DataLabel { get; set; }
}