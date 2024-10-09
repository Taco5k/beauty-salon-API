using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Item : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }
    #endregion
    
    #region Functional
    public ItemCreationType? CreationType { get; set; }

    public ItemType Type { get; set; }
    
    public decimal Price { get; set; }
    public decimal? Discount { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }

    [MaxLength(1024)]
    public string? Description { get; set; }

    public string? Img { get; set; }
    [MaxLength(32)]
    public List<string> Imgs { get; set; } = new List<string>();
    #endregion

    #region Many-To-N
    public ICollection<ItemTag> Tags { get; set; }
    #endregion

    #region Helper Methods
    public async Task<decimal> GetFinalPrice() =>
        Price * (Discount ?? 1);
    #endregion
}

public enum ItemCreationType
{
    SEEDED = 0,
    NORMAL_CURD = 2,
    BY_ANOTHER_FORM = 4
}

public enum ItemType
{
    SERVICE = 0,
    PRODUCT = 2
}