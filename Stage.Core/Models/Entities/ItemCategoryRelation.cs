using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class ItemCategoryRelation : BaseEntity
{
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public ItemCategory? Parent { get; set; }
    public Guid? ParentId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public ItemCategory? Child { get; set; }
    public Guid? ChildId { get; set; }
}