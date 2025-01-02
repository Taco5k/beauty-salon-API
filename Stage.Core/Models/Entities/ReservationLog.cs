using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;

namespace Stage.Core.Models.Entities;

public class ReservationLog : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User Actor { get; set; }
    public Guid ActorId { get; set; }
    
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Reservation Reservation { get; set; }
    public Guid ReservationId { get; set; }

    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Employee? Employee { get; set; }
    public Guid? EmployeeId { get; set; }
    #endregion
    
    #region Non-Functional
    public ReservationState State { get; set; }

    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }

    public List<string>? Notes { get; set; }

    public bool? IsWedding { get; set; }

    public ReservationReferral? Referral { get; set; }
    #endregion

    public static async Task Capture(Guid reservationId, Guid actorId, MasterDbContext dbContext)
    {
        var reservation = await dbContext.Reservations
            .Where(e => e.Id == reservationId)
            .FirstOrDefaultAsync();
        var reservationLog = new ReservationLog()
        {
            ReservationId = reservationId,
            EmployeeId = reservation.EmployeeId,
            
            DateStart = reservation.DateStart,
            DateEnd = reservation.DateEnd,
            
            Notes = reservation.Notes,
            
            IsWedding = reservation.IsWedding,
            
            Referral = reservation.Referral,
            
            State = reservation.State,
            ActorId = actorId
        };
        
        await dbContext.AddAsync(reservationLog);
        await dbContext.SaveChangesAsync();
    }
}
