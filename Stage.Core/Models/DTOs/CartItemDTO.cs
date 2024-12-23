using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;

namespace Stage.Core.Models.DTOs;

public class CartItemDTO : BaseDTO
{
    #region Auto
    public ItemDTOSimplified? Item { get; set; }

    public EmployeeDTOSimplified? Employee { get; set; }

    public DiscountDTO? Discount { get; set; }

    public int? Quantity { get; set; }
    #endregion
    
    #region Manual
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    #endregion
}

public class CartItemFormDTO : BaseFormDTO
{
    public Guid? Id { get; set; }
    
    [Required]
    public Guid ItemId { get; set; }
    
    public Guid? EmployeeId { get; set; }
    
    [Required]
    [Range(1, 500)]
    public int Quantity { get; set; }

    public DiscountUpdateDTO? Discount { get; set; }
}

public class CartItemDiscountForm
{
    [JsonIgnore]
    [BindNever]
    public Guid Id { get; set; }
    public DiscountFormDTO Discount { get; set; }
}