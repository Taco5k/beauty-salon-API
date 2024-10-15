using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class ReservationTagDTO : BaseDTO
{
    #region Auto
    public string? Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class ReservationTagFormDTO : BaseFormDTO
{
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
}

public class ReservationTagUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
}

public class ReservationTagFilter : BaseFilter
{
    public string? Name { get; set; }
}
