using System.ComponentModel.DataAnnotations;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class EmployeesGroupDTO : BaseDTO
{
    #region Auto
    public string? Name { get; set; }

    public List<EmployeeDTOSimplified> Employees { get; set; }
    public List<ItemDTOSimplified> Items { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class EmployeesGroupFormDTO : BaseFormDTO
{
    [Required]
    [MaxLength(128)]
    public string Name { get; set; }

    public List<Guid>? EmployeesIds { get; set; }
    public List<Guid>? ItemsIds { get; set; }
}

public class EmployeesGroupUpdateDTO : BaseUpdateDTO
{
    [MaxLength(128)] public string Name { get; set; }

    public List<Guid>? EmployeesIds { get; set; }
    public List<Guid>? ItemsIds { get; set; }
}

public class EmployeesGroupFilter : BaseFilter
{
    public string? Name { get; set; }

    public List<Guid>? EmployeesIds { get; set; }
    public List<Guid>? ItemsIds { get; set; }
}
