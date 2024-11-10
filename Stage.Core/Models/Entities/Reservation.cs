using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Reservation : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Creator { get; set; }
    public Guid? CreatorId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Customer? Customer { get; set; }
    public Guid? CustomerId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Item? Item { get; set; }
    public Guid? ItemId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Employee? Employee { get; set; }
    public Guid? EmployeeId { get; set; }

    public Cart? Cart { get; set; } = new Cart();
    #endregion
    
    #region Functional
    public long Serial { get; set; }
    
    public ReservationState State { get; set; }

    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public long? Duration { get; set; }
    #endregion
    
    #region Non-Functional
    public ReservationBelongsTo? BelongsTo { get; set; }
    
    [MaxLength(32)] public List<string> Notes { get; set; } = new List<string>();
    #endregion

    #region Many-To-N

    public ICollection<ReservationLog> Logs { get; set; } = new List<ReservationLog>();

    public ICollection<ReservationTag> Tags { get; set; }

    #endregion
}

public enum ReservationState
{
    PENDING = 0,
    WAITING = 2,
    PROCESSING = 4,
    
    DONE = 100,
    CANCELED = 102
}

public enum ReservationBelongsTo
{
    CLINIC = 0,
    SALON = 2
}