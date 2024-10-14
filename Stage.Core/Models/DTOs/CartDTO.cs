namespace Stage.Core.Models.DTOs;

public class CartDTO : BaseDTO
{
    #region Auto
    public ReservationDTO Reservation { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CartUpdateDTO : BaseUpdateDTO
{
}

public class CartFilter : BaseFilter
{
    public Guid? ReservationId { get; set; }
}
