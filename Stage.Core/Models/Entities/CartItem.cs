using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class CartItem : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Cart? Cart { get; set; }
    public Guid? CartId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Item? Item { get; set; }
    public Guid? ItemId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Employee? Employee { get; set; }
    public Guid? EmployeeId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Discount? Discount { get; set; } = new Discount();
    public Guid? DiscountId { get; set; }
    #endregion
    
    #region Functional
    public int Quantity { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    #endregion

    #region Helper Methods
    
    public decimal GetOriginalPrice() =>
        Item.Price * Quantity;

    public decimal GetFinalPrice() =>
        Discount.Calculate(Item.GetFinalPrice() * Quantity);

    #endregion
}
