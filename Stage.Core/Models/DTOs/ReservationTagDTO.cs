using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class ReservationTagDTO : BaseDTO
{
    #region Auto
    public string? Name { get; set; }
    
    public string? ColorHex { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class ReservationTagDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? ColorHex { get; set; }
} 

public class ReservationTagFormDTO : BaseFormDTO
{
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
}

public class ReservationTagUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
}

public class ReservationTagFilter : BaseFilter
{
    public string? Name { get; set; }
}
