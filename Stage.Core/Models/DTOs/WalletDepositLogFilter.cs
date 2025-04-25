namespace Stage.Core.Models.DTOs;

public class WalletDepositLogFilter : BaseFilter
{
    public Guid? CustomerId { get; set; }
    public bool? IsAdvancedPayment { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}