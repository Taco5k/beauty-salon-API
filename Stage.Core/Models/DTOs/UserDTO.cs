using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class UserDTO : BaseDTO
{
    #region Auto
    public StaticRole? Role { get; set; }

    public UserCreationType? CreationType { get; set; }

    public Lang? Lang { get; set; }
    
    
    public string? Email { get; set; }
    
    public string? Phone { get; set; }
    
    
    public string? Name { get; set; }
    public string? Img { get; set; }
    #endregion

    #region Manual
    #endregion
}

public class UserDTOSimplified
{
    public Guid? Id { get; set; }
    
    public string? Name { get; set; }
    
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Img { get; set; }
}

public class UserFormDTO : BaseFormDTO
{
    [Required] public StaticRole Role { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public UserCreationType CreationType { get; set; }

    
    [EmailAddress] 
    [MaxLength(320)] 
    public string? Email { get; set; }

    [MaxLength(16)] 
    public string? Phone { get; set; }
    
    [Required] 
    [MinLength(6)] 
    public string Password { get; set; }
    
    
    [Required]
    [StringLength(128, MinimumLength = 3)] 
    public string Name { get; set; }
    
    [MaxLength(64)] public string? Img { get; set; }
}
public class UserFormValidator : AbstractValidator<UserFormDTO>
{
    public UserFormValidator()
    {
    }
}

public class UserUpdateDTO : BaseUpdateDTO
{
    public Lang? Lang { get; set; }
    
    [EmailAddress] 
    [MaxLength(320)] 
    public string? Email { get; set; }
    
    [MaxLength(16)] 
    public string? Phone { get; set; }
    

    [MaxLength(128)] public string? Name { get; set; }
    
    [MaxLength(64)] public string? Img { get; set; }
    public StaticRole? Role { get; set; }
}

public class UserFilterDTO : BaseFilter
{
    public StaticRole? Role { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Name { get; set; }
}
