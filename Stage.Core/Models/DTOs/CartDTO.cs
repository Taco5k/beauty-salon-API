using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CartDTO : BaseDTO
{
    #region Auto
    public ReservationDTO Reservation { get; set; }

    public CartState? State { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CartDTOSimplified : BaseDTO
{
    #region Auto
    public CartState? State { get; set; }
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

    public CartState? State { get; set; }
}
