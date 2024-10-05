using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Customer : BaseEntity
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
    
    [MaxLength(16)]
    public string? Phone { get; set; }
    
    [MaxLength(64)]
    public string? Email { get; set; }
    #endregion
    
    #region Many-To-N
    #endregion
}
