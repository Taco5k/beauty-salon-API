using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class City : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Governorate Governorate { get; set; }
    public Guid GovernorateId { get; set; }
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
