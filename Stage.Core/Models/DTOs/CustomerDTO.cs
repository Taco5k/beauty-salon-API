using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Stage.Core.Models.DTOs;

public class CustomerDTO : BaseDTO
{
    #region Auto
    public Guid? CreatorId { get; set; }
    public string? CreatorName { get; set; }
    
    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CustomerDTOSimplified : BaseDTO
{
    #region Auto
    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CustomerFormDTO : BaseFormDTO
{
    [JsonIgnore]
    [BindNever]
    public Guid CreatorId { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
}

public class CustomerUpdateDTO : BaseUpdateDTO
{
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(128, MinimumLength = 2)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
}

public class CustomerFilter : BaseFilter
{
    public Guid? CreatorId { get; set; }
    public string? CreatorName { get; set; }
    
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
