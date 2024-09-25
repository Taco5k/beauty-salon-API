using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Stage.Core.Models.Entities;

public class PendingUser : BaseEntity
{
    #region Functional
    public string OTP { get; set; }
    public int LeftTrials { get; set; } = 6;
    #endregion

    #region Non-Functional
    [MaxLength(128)] public string? Email { get; set; }

    [JsonIgnore] public Byte[] PasswordHash { get; set; }
    [JsonIgnore] public Byte[] PasswordSalt { get; set; }
    #endregion
}