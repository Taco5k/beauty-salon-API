using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Employee : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public EmployeeJobTitle? JobTitle { get; set; }
    public Guid? JobTitleId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public ItemCategory? ItemCategory { get; set; }
    public Guid?  ItemCategoryId { get; set; }
    #endregion
    
    #region Functional
    public string? FrappeId { get; set; }
    
    public long Serial { get; set; }
    
    public CreationType CreationType { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }

    public Gender Gender { get; set; } = Entities.Gender.MALE;
    
    [MaxLength(16)]
    public string? Phone { get; set; }
    
    [MaxLength(64)]
    public string? Email { get; set; }
    
    [MaxLength(1024)]
    public string? Notes { get; set; }
    
    public decimal? Salary { get; set; }

    [MaxLength(7)]
    public string? ColorHex { get; set; }
    

    public DateTime? DateOfBirth { get; set; }
    public DateTime? DateOfJoining { get; set; }
    #endregion
    
    #region Many-To-N
    public ICollection<EmployeeJobSpecification> JobSpecifications { get; set; } = new List<EmployeeJobSpecification>();

    public ICollection<EmployeesGroup> Groups { get; set; }
    #endregion
}