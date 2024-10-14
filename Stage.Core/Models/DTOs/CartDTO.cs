using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CartDTO : BaseDTO
{
    #region Auto
    public ReservationDTOSimplified Reservation { get; set; }

    public CartState? State { get; set; }

    public List<CartItemDTO>? Items { get; set; }
    #endregion
    
    #region Manual
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    #endregion
} 

public class CartDTOSimplified : BaseDTO
{
    #region Auto
    public CartState? State { get; set; }

    public List<CartItemDTO>? Items { get; set; } = new List<CartItemDTO>();

    #endregion

    #region Manual

    #endregion
} 

public class CartUpdateDTO : BaseUpdateDTO
{
    public List<CartItemFormDTO> Items { get; set; } = new List<CartItemFormDTO>();
}

public class CartFilter : BaseFilter
{
    public Guid? ReservationId { get; set; }

    public CartState? State { get; set; }
}