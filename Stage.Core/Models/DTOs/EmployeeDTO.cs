using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class EmployeeDTO : BaseDTO
{
    #region Auto
    public EmployeeJobTitleDTOSimplified JobTitle { get; set; }
    public List<EmployeeJobSpecificationDTO>? JobSpecifications { get; set; }
    
    public CreationType CreationType { get; set; }

    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }
    #endregion

    #region Manual
    public string? Serial { get; set; }
    #endregion
}

public class EmployeeFormDTO : BaseFormDTO
{
    [BindNever]
    [JsonIgnore]
    public long Serial { get; set; }
    
    public Guid? JobTitleId { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }

    public List<Guid>? JobSpecificationsIds { get; set; }
}

public class EmployeeUpdateDTO : BaseUpdateDTO
{
    public Guid? JobTitleId { get; set; }
    
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }
    
    public List<Guid>? JobSpecificationsIds { get; set; }
}

public class EmployeeFilter : BaseFilter
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
