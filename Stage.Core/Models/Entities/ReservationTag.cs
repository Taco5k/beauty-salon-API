using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.Entities;

public class ReservationTag : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    [MaxLength(128)]
    public string Name { get; set; }
    #endregion
    
    #region Non-Functional
    [MaxLength(7)]
    public string? ColorHex { get; set; }
    #endregion
    
    #region Many-To-N

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    #endregion
}
