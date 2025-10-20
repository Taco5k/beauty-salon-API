namespace Stage.Core.Models.Entities;

public class AllTransactionsLogs : BaseEntity
{
    public decimal Amount { get; set; }
    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public Guid? CartId { get; set; }
    public Cart? Cart { get; set; }
    public AllTransactionsLogType Type { get; set; }
    public  ItemCategoryBelongsTo? BelongsTo { get; set; }
    public bool IsDelayedPayment { get; set; } = false;
    
    
}

public enum AllTransactionsLogType
{
    Deposit = 0,
    PayWithWallet = 1,
    PayWithCash = 2,
    AdvancedPayment = 3,
    
}