using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class SystemSettingsDTO : BaseDTO
{
    #region Auto
    public string? UrlWebsite { get; set; }
    public string? UrlFacebook { get; set; }
    public string? UrlLinkedin { get; set; }
    public string? UrlInstagram { get; set; }
    public string? PhoneWhatsapp { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class SystemSettingsUpdateDTO
{
    [MaxLength(256)]
    public string? UrlWebsite { get; set; }
    [MaxLength(256)]
    public string? UrlFacebook { get; set; }
    [MaxLength(256)]
    public string? UrlLinkedin { get; set; }
    [MaxLength(256)]
    public string? UrlInstagram { get; set; }
    [MaxLength(16)]
    public string? PhoneWhatsapp { get; set; }
}