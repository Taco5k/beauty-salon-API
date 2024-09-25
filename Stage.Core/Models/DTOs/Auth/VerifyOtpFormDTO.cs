using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs.Auth;

public class VerifyRegisterFormDTO
{
    [Required] public Guid Id { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string OTP { get; set; }
}