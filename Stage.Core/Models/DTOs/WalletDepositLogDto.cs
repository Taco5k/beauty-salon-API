namespace Stage.Core.Models.DTOs;

public class WalletDepositLogDto : BaseDTO
{
    public decimal? Amount { get; set; }
    public Guid? CustomerId { get; set; }
    public CustomerDTOSimplified? Customer { get; set; }
    public bool? IsAdvancedPayment { get; set; }
}