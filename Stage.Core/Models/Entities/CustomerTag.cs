using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Entities;

public class CustomerTag : BaseEntity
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
    public ICollection<Customer> Customers { get; set; }
    #endregion
}
