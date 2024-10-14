namespace Stage.Core.Models.DTOs;

public class CartItemDTO : BaseDTO
{
    #region Auto
    public ItemDTOSimplified? Item { get; set; }

    public int? Quantity { get; set; }
    #endregion
    
    #region Manual
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    #endregion
}

public class CartItemFormDTO : BaseFormDTO
{
    public Guid? ItemId { get; set; }
    public int? Quantity { get; set; }
}