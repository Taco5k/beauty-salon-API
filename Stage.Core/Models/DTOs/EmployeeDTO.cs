using System.ComponentModel.DataAnnotations;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class EmployeeDTO : BaseDTO
{
    #region Auto
    public EmployeeCreationType CreationType { get; set; }

    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }
    #endregion

    #region Manual

    #endregion
}

public class EmployeeFormDTO : BaseFormDTO
{
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }
}

public class EmployeeUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }
}

public class EmployeeFilter : BaseFilter
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
