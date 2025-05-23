using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.Statistics;

public class TransactionsStatisticsFilter  : CartFilter
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    
    public bool UseCartFilter { get; set; } = false;
}