using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ReservationLogDTO : BaseDTO
{
    #region Auto
    public Guid? ReservationId { get; set; }
    
    public UserDTOSimplified Actor { get; set; }
    
    public EmployeeDTOSimplified Employee { get; set; }
    
    public ReservationState State { get; set; }

    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }

    public List<string>? Notes { get; set; }

    public bool? IsWedding { get; set; }

    public ReservationReferral? Referral { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class ReservationLogFilter : BaseFilter
{
    public Guid? ReservationId { get; set; }
}
