using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class EmployeeDTO : BaseDTO
{
    #region Auto
    public EmployeeJobTitleDTOSimplified JobTitle { get; set; }
    public ItemCategoryDTOSimplified? ItemCategory { get; set; }
    public List<EmployeeJobSpecificationDTO>? JobSpecifications { get; set; }
    
    public CreationType CreationType { get; set; }

    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }

    public decimal? Salary { get; set; }

    public string? ColorHex { get; set; }

    public Gender Gender { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion

    #region Manual
    public string? Serial { get; set; }
    

    public List<Guid>? GroupsIds { get; set; }
    #endregion
}
public class EmployeeDTOSimplified
{
    #region Auto
    public Guid? Id { get; set; }
    
    public string? JobTitleName { get; set; }

    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }

    public decimal? Salary { get; set; }

    public string? ColorHex { get; set; }

    public Gender? Gender { get; set; }
    public string? ItemCategoryName { get; set; }
    public string? ItemCategoryColorHex { get; set; }
    #endregion

    #region Manual
    public string? Serial { get; set; }
    #endregion
}

public class EmployeeDTOFrappe
{
    public string NamingSeries { get; set; } = "HR-EMP-";
    
    public string FirstName { get; set; }
    public string Gender { get; set; }
    
    public DateTime DateOfBirth { get; set; }
    public DateTime DateOfJoining { get; set; }

    public string Status { get; set; } = "Active";

    public string Company { get; set; } = "Stage";
}

public class EmployeeFormDTO : BaseFormDTO
{
    #region Internal
    [BindNever]
    [JsonIgnore]
    public long Serial { get; set; }
    #endregion
    
    public Guid? ItemCategoryId { get; set; }
    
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
    
    [Range(1, (double)decimal.MaxValue)] 
    public decimal? Salary { get; set; }

    [StringLength(7, MinimumLength = 7)]
    public string ColorHex { get; set; }

    public Gender? Gender { get; set; }

    public List<Guid>? JobSpecificationsIds { get; set; }
    public List<Guid>? GroupsIds { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

}

public class EmployeeUpdateDTO : BaseUpdateDTO
{
    public Guid? ItemCategoryId { get; set; }
    
    public Guid? JobTitleId { get; set; }
    
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }
    
    [Range(1, (double)decimal.MaxValue)]
    public decimal? Salary { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string ColorHex { get; set; }
    
    public Gender? Gender { get; set; }
    
    public List<Guid>? JobSpecificationsIds { get; set; }
    public List<Guid>? GroupsIds { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

}

public class EmployeeFilter : BaseFilter
{
    public Guid? ItemCategoryId { get; set; }
    public Guid? ItemId { get; set; }
    
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public Gender? Gender { get; set; }

    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }

    public string? NameOrPhone { get; set; }
}