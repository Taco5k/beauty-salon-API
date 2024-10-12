using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class EmployeeJobSpecification : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? User { get; set; }
    public Guid? UserId { get; set; }
    #endregion
    
    #region Functional
    public CreationType? CreationType { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    #endregion
    
    #region Many-To-N

    public ICollection<Employee> Employees { get; set; }
    #endregion
}