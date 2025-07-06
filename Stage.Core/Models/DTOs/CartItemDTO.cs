using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CartItemDTO : BaseDTO
{
    #region Auto
    public ItemDTOSimplified? Item { get; set; }
    public long? CartSerial { get; set; }
    public Guid? CartId { get; set; }
    
    public CustomerDTOSimplified? Customer { get; set; }

    public EmployeeDTOSimplified? Employee { get; set; }
    public string? ColorHexCategory { get; set; }
    public List<string>? ColorHexParentCategorys { get; set; }

    public DiscountDTO? Discount { get; set; }

    public int? Quantity { get; set; }
    #endregion
    
    #region Manual
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    public ItemCategoryBelongsTo BelongsTo { get; set; }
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
public class CartItemFilter : BaseFilter
{
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CategoryName { get; set; }
    public string? ParentCategoryName { get; set; }
    public string? EmployeeName { get; set; }
    public string? ItemName { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    
    
}