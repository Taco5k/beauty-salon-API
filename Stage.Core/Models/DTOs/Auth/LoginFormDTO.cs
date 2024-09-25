using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace Stage.Core.Models.DTOs.Auth;

public class LoginFormDTO
{
    [Required] [EmailAddress] [MaxLength(128)] public string? Email { get; set; }

    [Required] [MinLength(6)] public string Password { get; set; }
}

public class LoginFormFluentValidator : AbstractValidator<LoginFormDTO>
{
    public LoginFormFluentValidator()
    {
    }
}