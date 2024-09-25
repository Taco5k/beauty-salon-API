using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace Stage.Core.Models.DTOs.Auth;

public class RegisterFormDTO
{
    [Required] [EmailAddress] [MaxLength(128)] public string Email { get; set; }
    
    [StringLength(30, MinimumLength = 6)]
    public string Password { get; set; }
}

public class RegisterFormValidator : AbstractValidator<RegisterFormDTO>
{
    
}

public enum OtpDestination
{
    EMAIL = 0,
    PHONE = 1
}