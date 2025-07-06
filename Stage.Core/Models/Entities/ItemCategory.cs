using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class ItemCategory : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }

    [DeleteBehavior(DeleteBehavior.Cascade)]
    public ItemCategory? Parent { get; set; }  // not sure what is the purpose of this since i think it always  null
    public Guid? ParentId { get; set; }
    #endregion
    
    #region Functional
    public int Depth { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    
    [MaxLength(7)]
    public string? ColorHex { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion
    
    #region Many-To-N

    public ICollection<Item> Items { get; set; }
    public ICollection<ItemCategoryRelation> Parents { get; set; } = new List<ItemCategoryRelation>(); // use this one
    public ICollection<ItemCategoryRelation> Children { get; set; } = new List<ItemCategoryRelation>();

    #endregion
}

public enum ItemCategoryBelongsTo
{
    CLINIC = 0,
    SALON = 2
}