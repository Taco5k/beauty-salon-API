using Stage.Core.Models.DTOs;

namespace Stage.Core.Models.Statistics;

public class TransactionsStatisticsFilter 
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    
    public CartFilter? CartFilter { get; set; }
}