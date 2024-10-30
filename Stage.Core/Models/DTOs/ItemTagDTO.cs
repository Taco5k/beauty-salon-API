using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Stage.Core.Models.DTOs;

public class ItemTagDTO : BaseDTO
{
    #region Auto
    public UserDTOSimplified Creator { get; set; }
    
    public string? Name { get; set; }
    
    public string? ColorHex { get; set; }
    #endregion
    
    #region Manual
    #endregion
}

public class ItemTagDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? ColorHex { get; set; }
}


public class ItemTagFormDTO : BaseFormDTO
{
    [JsonIgnore]
    [BindNever]
    public Guid? CreatorId { get; set; }

    [Required]
    [StringLength(128,MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
}

public class ItemTagUpdateDTO : BaseUpdateDTO
{
    [StringLength(128,MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
}

public class ItemTagFilter : BaseFilter
{
    public string? Name { get; set; }
}