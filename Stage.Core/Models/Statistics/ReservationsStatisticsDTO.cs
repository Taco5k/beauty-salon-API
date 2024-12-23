using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Statistics;

public class ReservationsStatisticsDTO
{
    public List<int> Counts { get; set; }
}

public class ReservationsStatisticsFilter
{
    public int Year { get; set; } = DateTime.UtcNow.Year;
    [Range(1, 12)] public int Month { get; set; } = DateTime.UtcNow.Month;
}