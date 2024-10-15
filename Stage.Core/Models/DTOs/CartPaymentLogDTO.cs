using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CartPaymentLogDTO : BaseDTO
{
    #region Auto
    public CartDTOSimplified? Cart { get; set; }
    
    public decimal? PricePaid { get; set; }

    public CartState? CartState { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CartPaymentLogFilter : BaseFilter
{
    public Guid? CartId { get; set; }
    public decimal? MinPaidPrice { get; set; }
    public decimal? MaxPaidPrice { get; set; }
}
