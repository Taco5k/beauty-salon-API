using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class ItemTag : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }
    #endregion
    
    #region Functional
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    
    [MaxLength(8)]
    public string? ColorHex { get; set; }
    #endregion
    
    #region Many-To-N

    public ICollection<Item> Items { get; set; } = new List<Item>();

    #endregion
}
