using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ReservationLogDTO : BaseDTO
{
    #region Auto
    public Guid? ReservationId { get; set; }
    
    public UserDTOSimplified Actor { get; set; }
    
    public ReservationState State { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class ReservationLogFilter : BaseFilter
{
    public Guid? ReservationId { get; set; }
}
