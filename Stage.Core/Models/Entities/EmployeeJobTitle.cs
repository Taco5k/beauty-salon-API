using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class EmployeeJobTitle : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    public EmployeeJobTitleCreationType? CreationType { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    #endregion
    
    #region Many-To-N
    public ICollection<Employee> Employees { get; set; }
    #endregion
}

public enum EmployeeJobTitleCreationType
{
    SEEDED = 0,
    NORMAL_CRUD = 2,
    BY_ANOTHER_FORM = 4
}