using System.ComponentModel.DataAnnotations;

namespace Stage.Core.Models.DTOs;

public class DiscountDTO
{
    #region Auto
    public decimal? Percentage { get; set; }
    public decimal? Amount { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class DiscountFormDTO : BaseFormDTO
{
    [Range(0, 1)]
    public decimal? Percentage { get; set; }

    [Range(0, (double)decimal.MaxValue)]
    public decimal? Amount { get; set; }
}

public class DiscountUpdateDTO : BaseUpdateDTO
{
     [Range(0, 1)]
     public decimal? Percentage { get; set; }

     [Range(0, (double)decimal.MaxValue)]
     public decimal? Amount { get; set; }
}
