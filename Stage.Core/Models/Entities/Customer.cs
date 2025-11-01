using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Customer : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Governorate? Governorate { get; set; }
    public Guid? GovernorateId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public City? City { get; set; }
    public Guid? CityId { get; set; }

    public CustomerWallet? Wallet { get; set; } = new CustomerWallet();
    #endregion
    
    #region Functional
    public string? FrappeId { get; set; }
    
    public long Serial { get; set; }
    
    public CreationType CreationType { get; set; }

    public string? Qr { get; set; }
    
    
    [MaxLength(4)]
    public string? PhoneCountryCode { get; set; }
    
    [MaxLength(12)]
    public string? Phone { get; set; }
    
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    
    
    [MaxLength(64)]
    public string? Email { get; set; }

    [MaxLength(1024)]
    public string? Notes { get; set; }

    [MaxLength(128)]
    public string? Img { get; set; }

    public DateTime? Birthdate { get; set; }

    public Gender? Gender { get; set; }
    public CustomerType Type { get; set; }= CustomerType.REGULAR;
    #endregion
    
    
    #region Many-To-N
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    
    public ICollection<Cart> Carts { get; set; }

    public ICollection<CustomerTag> Tags { get; set; }
    public ICollection<AllTransactionsLogs> AllTransactionsLogs { get; set; } = new List<AllTransactionsLogs>();
    #endregion
}

public enum Gender
{
    MALE = 0,
    FEMALE = 1
}
public enum CustomerType
{
    REGULAR = 0,
    VIP = 1,
    EMPLOYEE = 2
}