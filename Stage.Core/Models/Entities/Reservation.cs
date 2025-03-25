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
    #endregion
    
    #region Functional
    public long Serial { get; set; }
    
    public ReservationState State { get; set; }

    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }     // this is useless cuz we can calculate it from DateStart and Duration so we can remove it
    
    public DateTime? DateWaiting { get; set; }
    public DateTime? DateProcessing { get; set; }
    public DateTime? DateDone { get; set; }
    public DateTime? DateCanceled { get; set; }
    public DateTime? DateConfirmed { get; set; }
    public DateTime? DateReached { get; set; }
    public DateTime? DateReachedLate { get; set; }
    public DateTime? DateNotReached { get; set; }
    public long? Duration { get; set; }

    public string? Qr { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(32)] public List<string> Notes { get; set; } = new List<string>();

    public bool? IsWedding { get; set; }

    public ReservationReferral? Referral { get; set; }

    public DateTime? DateOfExit { get; set; }
    #endregion

    #region Many-To-N

    public ICollection<ReservationLog> Logs { get; set; } = new List<ReservationLog>();

    #endregion
}

public enum ReservationState
{
    PENDING = 0,
    WAITING = 2,
    PROCESSING = 4,
    
    DONE = 100,
    CANCELED = 102,
    
    CONFIRMED = 1000,
    REACHED = 1002,
    REACHED_LATE = 1004,
    NOT_REACHED = 1006
}

public enum ReservationReferral
{
    FACEBOOK = 0,
    INSTAGRAM = 2,
    REC_A = 4,
    REC_B = 6,
    REC_C = 8,
    PHONE_A = 10,
    PHONE_B = 12,
    PHONE_C = 14,
    DUMMY = 69
}