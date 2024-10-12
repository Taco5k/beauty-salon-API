using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Customer : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }
    #endregion
    
    #region Functional
    public long Serial { get; set; }
    
    public CustomerCreationType CreationType { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(128)]
    public string Name { get; set; }
    
    [MaxLength(16)]
    public string? Phone { get; set; }
    
    [MaxLength(64)]
    public string? Email { get; set; }

    [MaxLength(1024)]
    public string? Notes { get; set; }

    [MaxLength(128)]
    public string? Img { get; set; }

    public Gender? Gender { get; set; }
    #endregion
    
    #region Many-To-N
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public ICollection<CustomerTag> Tags { get; set; }
    #endregion
}

public enum CustomerCreationType
{
    SEEDED = 0,
    NORMAL_CRUD = 2,
    BY_ANOTHER_FORM = 4
}

public enum Gender
{
    MALE = 0,
    FEMALE = 1
}