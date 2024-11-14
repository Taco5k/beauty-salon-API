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
    public ItemCategory? Parent { get; set; }
    public Guid? ParentId { get; set; }
    #endregion
    
    #region Functional
    //public ItemCategoryDepth Depth { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    
    [MaxLength(7)]
    public string? ColorHex { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    #endregion
    
    #region Many-To-N
    #endregion
}

public enum ItemCategoryBelongsTo
{
    CLINIC = 0,
    SALON = 2
}

public enum ItemCategoryDepth
{
    FIRST = 1,
    SECOND = 2
}