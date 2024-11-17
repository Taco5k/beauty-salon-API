using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Entities;

public class Governorate : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    #endregion
    
    #region Many-To-N
    #endregion
}
