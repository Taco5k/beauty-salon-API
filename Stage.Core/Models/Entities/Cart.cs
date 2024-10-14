using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Cart : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Reservation? Reservation { get; set; }
    public Guid? ReservationId { get; set; }
    #endregion
    
    #region Functional
    public CartState State { get; set; } = CartState.PENDING;

    public decimal? PricePaid { get; set; }
    public decimal? PriceTotal { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    #endregion

    #region Helper Methods
    public decimal GetOriginalPrice() =>
        Items.Sum(e => e.GetOriginalPrice());
    
    public decimal GetFinalPrice() =>
        Items.Sum(e => e.GetFinalPrice());
    #endregion
}

public enum CartState
{
    PENDING = 0,
    PROCESSING = 2,
    
    INVOICE = 4,
    
    COMPLETED = 10,
    CANCELED = 12
}