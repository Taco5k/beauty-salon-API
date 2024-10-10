using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class CustomerTagDTO : BaseDTO
{
    #region Auto
    public string? Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
}

public class CustomerTagDTOSimplified
{
    public string? Name { get; set; }
}

public class CustomerTagFormDTO : BaseFormDTO
{
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
}

public class CustomerTagUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
}

public class CustomerTagFilter : BaseFilter
{
    public string? Name { get; set; }
}
