namespace Stage.Core.Models.DTOs;

public class ItemCategoryRelationFormDTO
{
    public Guid ParentId { get; set; }
    public Guid ChildId { get; set; }
}