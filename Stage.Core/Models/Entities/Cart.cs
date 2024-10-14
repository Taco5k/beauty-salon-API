using Microsoft.EntityFrameworkCore;

namespace Stage.Core.Models.Entities;

public class Cart : BaseEntity
{
    #region One-To-N
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Reservation? Reservation { get; set; }
    public Guid? ReservationId { get; set; }
    #endregion
    
    #region Functional
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    #endregion
}
