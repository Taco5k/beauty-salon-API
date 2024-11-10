using Microsoft.EntityFrameworkCore;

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
    #endregion
}
