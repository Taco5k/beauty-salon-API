using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;

namespace Stage.Core.Models.Entities;

public class CustomerWallet : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Customer Customer { get; set; }
    public Guid CustomerId { get; set; }
    #endregion
    
    #region Functional
    public decimal Balance { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    public ICollection<CustomerWallet> Wallets { get; set; } = new List<CustomerWallet>();
    #endregion

    #region Helper Methods

    public static async Task CutPrice(MasterDbContext context, Guid customerId ,decimal? amount, Guid actorId, Guid cartId)
    {
        if (amount == null || amount == 0)
            return;
        
        var wallet = await context.GetOrException<CustomerWallet>(e => e.CustomerId == customerId);

        wallet.Balance -= amount.Value;
        context.Update(wallet);
        await context.SaveChangesAsync();

        await CustomerWalletLog.CaptureWalletActionAddLog(
            actorId,
            wallet.Id,
            cartId,
            amount.Value,
            CustomerWalletLogAction.PAY,
            context);
    }

    #endregion
}
