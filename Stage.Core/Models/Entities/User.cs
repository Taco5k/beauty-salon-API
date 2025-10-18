using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Stage.Core.Models.Entities;

public class User : BaseEntity
{
    #region Auth
    public StaticRole Role { get; set; }
    
    [MaxLength(320)] public string? Email { get; set; }
    
    [JsonIgnore] public byte[] PasswordHash { get; set; }
    [JsonIgnore] public byte[] PasswordSalt { get; set; }
    #endregion

    #region Functional
    public UserCreationType CreationType { get; set; }

    public Lang Lang { get; set; } = Lang.EN;
    #endregion

    #region Non-Functional
    [MaxLength(16)] public string? Phone { get; set; }
    
    [MaxLength(128)] public string Name { get; set; }
    
    [MaxLength(64)] public string? Img { get; set; }
    #endregion

    #region Many-To-N
    public ICollection<Notification> NotificationsSent { get; set; } = new List<Notification>();
    public ICollection<Notification> NotificationsReceived { get; set; } = new List<Notification>();
    
    public ICollection<Cart>? CartsSetToInvoice { get; set; } = new List<Cart>();
    public ICollection<Cart>? CartsItemsModified { get; set; } = new List<Cart>();
    #endregion
}

public enum StaticRole
{
    SUPER_ADMIN = 0,
    
    ADMIN = 10,
    REC = 12,
    DEP = 14,
    DOC = 16,  // doctor
    
    DUMMY = 69,
}
public enum UserCreationType
{
    SEEDED = 0,
    NORMAL_CRUD = 2
}

public enum Lang
{
    EN,
    AR,
    KU
}
