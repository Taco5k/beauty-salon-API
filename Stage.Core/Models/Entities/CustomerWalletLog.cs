using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;

namespace Stage.Core.Models.Entities;

public class CustomerWalletLog : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public CustomerWallet? Wallet { get; set; }
    public Guid? WalletId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Actor { get; set; }
    public Guid? ActorId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Cart? Cart { get; set; }
    public Guid? CartId { get; set; }
    #endregion
    
    #region Functional
    public decimal Amount { get; set; }

    public CustomerWalletLogAction Action { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    #endregion

    #region Methods

    public static async Task CaptureWalletActionAddLog(Guid actorId, Guid walletId, Guid? cartId, decimal amount,
        CustomerWalletLogAction action, MasterDbContext context)
    {
        var log = new CustomerWalletLog()
        {
            ActorId = actorId,
            WalletId = walletId,
            CartId = cartId,
            Amount = amount,
            Action = action
        };
        await context.CustomerWalletLogs.AddAsync(log);
        await context.SaveChangesAsync();
    }

    #endregion
}

public enum CustomerWalletLogAction
{
    ADD = 0,
    PAY = 2
}