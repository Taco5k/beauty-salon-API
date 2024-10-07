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
    #endregion
    
    #region Non-Functional
    public ReservationState State { get; set; }
    #endregion

    public static async Task Capture(Guid reservationId, Guid actorId, MasterDbContext dbContext)
    {
        var reservation = await dbContext.Reservations
            .Where(e => e.Id == reservationId)
            .FirstOrDefaultAsync();
        var reservationLog = new ReservationLog()
        {
            ReservationId = reservationId,
            State = reservation.State,
            ActorId = actorId
        };
        
        await dbContext.AddAsync(reservationLog);
        await dbContext.SaveChangesAsync();
    }
}
