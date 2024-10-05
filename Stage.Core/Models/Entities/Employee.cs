using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Entities;

public class Employee : BaseEntity
{
    #region One-To-N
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
