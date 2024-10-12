using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class EmployeeJobSpecificationDTO : BaseDTO
{
    #region Auto

    public string? Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 
public class EmployeeJobSpecificationDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
} 

public class EmployeeJobSpecificationFormDTO : BaseFormDTO
{
    [Required]
    [StringLength(128, MinimumLength = 2)] 
    public string Name { get; set; }
}

public class EmployeeJobSpecificationUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)] 
    public string Name { get; set; }
}

public class EmployeeJobSpecificationFilter : BaseFilter
{
    public string? Name { get; set; }
}