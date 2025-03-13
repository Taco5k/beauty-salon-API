using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Helpers;

namespace Stage.Core.Models.Entities;

public class Item : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Discount Discount { get; set; } = new Discount();
    public Guid? DiscountId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public ItemCategory Category { get; set; }
    public Guid CategoryId { get; set; }
    public  string? barcode { get; set; }
    #endregion
    
    #region Functional
    public string? FrappeId { get; set; }
    
    public long Serial { get; set; }
    
    public CreationType? CreationType { get; set; }

    public ItemType Type { get; set; }
    
    public ItemState State { get; set; }
    
    public decimal Price { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }

    [MaxLength(1024)]
    public string? Description { get; set; }

    public string? Img { get; set; }
    [MaxLength(32)]
    public List<string> Imgs { get; set; } = new List<string>();

    public float? Duration { get; set; }

    [MaxLength(7)]
    public string? ColorHex { get; set; }
    #endregion

    #region Many-To-N

    public ICollection<EmployeesGroup> EmployeesGroups { get; set; }
    #endregion

    #region Helper Methods

    public decimal GetFinalPrice() =>
        Discount?.Calculate(Price) ?? Price;

    public async Task EnsureFinalPriceIsValid()
    {
        if (GetFinalPrice() <= 0)
            ErrResponseThrower.BadRequest("Item price is negative");
    }

    #endregion
}

public enum ItemType
{
    SERVICE = 0,
    PRODUCT = 2
}

public enum ItemState
{
    ACTIVE = 0,
    FROZEN = 2
}