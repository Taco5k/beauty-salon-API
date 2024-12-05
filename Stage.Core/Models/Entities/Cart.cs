using Microsoft.EntityFrameworkCore;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Models.Entities;

public class Cart : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Customer Customer { get; set; }
    public Guid CustomerId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Discount? Discount { get; set; }
    public Guid? DiscountId { get; set; }
    #endregion
    
    #region Functional
    public long Serial { get; set; }
    
    public CartState State { get; set; } = CartState.PROCESSING;

    public decimal? PricePaid { get; set; }
    public decimal? PriceTotal { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public ICollection<CartPaymentLog> PaymentLogs { get; set; }
    #endregion

    #region Helper Methods
    public decimal GetOriginalPrice() =>
        Items.Sum(e => e.GetOriginalPrice());
    
    public decimal GetFinalPrice() =>
        Discount.Calculate(Items.Sum(e => e.GetFinalPrice()));

    public void EnsurePaidPriceIsValid()
    {
        if (PricePaid > PriceTotal)
            ErrResponseThrower.BadRequest("Paid price is greater than total price");

        if (PricePaid == PriceTotal)
            State = CartState.COMPLETED;
    }

    public bool IsValidToRemoveOrAddItems() =>
        State is CartState.PROCESSING or CartState.CLOSED;
    
    public bool IsValidToModifyCartItemsIds() =>
        State is CartState.PROCESSING or CartState.CLOSED;

    #endregion
}


public enum CartState
{
    PENDING = 0,
    PROCESSING = 2,
    CLOSED = 3,
    
    INVOICE = 4,
    
    COMPLETED = 10,
    CANCELED = 12
}