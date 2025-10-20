namespace Stage.Core.Models.DTOs;

public class TransactionsStatisticsDto 
{
    //public decimal? OverAllTotal { get; set; }
    public decimal? TotalDeposits { get; set; }
    public decimal? TotalAdvancedPayments { get; set; }
    public decimal? TotalAmountPaidWithWallet { get; set; }
    public decimal? TotalCashIncome { get; set; }      // includes deposits and cash payments
    public decimal? TotalInvoiceAmount { get; set; }
    public decimal? TotalRemainingPrice { get; set; } // remaining price of all carts
    public decimal? TotalDelayedPayments { get; set; } // payments that were delayed and got paid now
}