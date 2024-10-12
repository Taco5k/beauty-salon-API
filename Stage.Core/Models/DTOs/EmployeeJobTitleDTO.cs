using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class EmployeeJobTitleDTO : BaseDTO
{
    #region Auto
    public CreationType CreationType { get; set; }
    
    public string? Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class EmployeeJobTitleDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
} 

public class EmployeeJobTitleFormDTO : BaseFormDTO
{
    [BindNever]
    [JsonIgnore]
    public CreationType? CreationType { get; set; }
    
    [BindNever]
    [JsonIgnore]
    public Guid? CreatorId { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
}

public class EmployeeJobTitleUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
}

public class EmployeeJobTitleFilter : BaseFilter
{
    public string? Name { get; set; }
}
