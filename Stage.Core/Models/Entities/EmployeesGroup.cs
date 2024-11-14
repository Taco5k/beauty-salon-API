using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Entities;

public class EmployeesGroup : BaseEntity
{
    #region One-To-N
    [MaxLength(128)]
    public string Name { get; set; }
    #endregion
    
    #region Functional
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    public ICollection<Employee> Employees { get; set; }
    public ICollection<Item> Items { get; set; }
    #endregion
}