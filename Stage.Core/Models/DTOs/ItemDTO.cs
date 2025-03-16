using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ItemDTO : BaseDTO
{
    #region Auto
    public UserDTOSimplified? Creator { get; set; }

    public DiscountDTO Discount { get; set; }
    
    public ItemCategoryDTOSimplified Category { get; set; }

    public CreationType? CreationType { get; set; }
     
    public ItemType? Type { get; set; }
    
    public ItemState? State { get; set; }


    public string? Name { get; set; }
    public string? Description { get; set; }
    
    public string? Img { get; set; }
    public List<string>? Imgs { get; set; }

    public float? Duration { get; set; }
    
    [MaxLength(7)]
    public string? ColorHex { get; set; }
    #endregion
    
    #region Manual
    public string? Serial { get; set; }
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }

    public List<Guid>? EmployeesGroupsIds { get; set; }
    #endregion
    public  string? barcode { get; set; }
} 

public class ItemDTOSimplified
{
    #region Auto
    public Guid? Id { get; set; }
    
    public DiscountDTO Discount { get; set; }

    public CreationType? CreationType { get; set; }
     
    public ItemType? Type { get; set; }
    
    public ItemState? State { get; set; }


    public string? Name { get; set; }
    public string? Description { get; set; }
    
    public string? Img { get; set; }
    public List<string>? Imgs { get; set; }
    
    public float? Duration { get; set; }
    
    [MaxLength(7)]
    public string? ColorHex { get; set; }

    public string? CategoryName { get; set; }
   
    public string? CategoryColorHex { get; set; }
    #endregion
    
    #region Manual
    public string? Serial { get; set; }
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    public List<string> ParentCategoryNames { get; set; }
    #endregion
}

public class ItemDTOFrappe
{
    public string ItemCode { get; set; } // Map from Serial or Name
    public string ItemName { get; set; } // Map from Name
    public string Description { get; set; } // Optional
    public decimal StandardRate { get; set; } // Map from Price
    public string ItemGroup { get; set; } = "Stage"; // Default value
    public string StockUOM { get; set; } = "Nos"; // Default value
    public bool IsStockItem { get; set; } = false;
}

public class ItemPriceDTOFrappe
{
    public string PriceList { get; set; } = "Stage";
    public string ItemCode { get; set; } // Map from Name
    public string PriceListRate { get; set; } // Optional
}

public class ItemFormDTO : BaseFormDTO
{
    [JsonIgnore]
    [BindNever]
    public long Serial { get; set; }
    public  string? barcode { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public Guid? CreatorId { get; set; }

    [JsonIgnore]
    [BindNever]
    public CreationType? CreationType { get; set; }

    [Required] 
    public Guid CategoryId { get; set; }
    
    [Required]
    public ItemType Type { get; set; }
    
    [Required]
    public ItemState State { get; set; }
    
    [Required]
    [Range(1, (double)decimal.MaxValue)]
    public decimal Price { get; set; }
    
    [Required]
    public DiscountFormDTO? Discount { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [MaxLength(1024)]
    public string? Description { get; set; }

    public string? Img { get; set; }
    [MaxLength(32)]
    public List<string>? Imgs { get; set; }

    [Range(0, float.MaxValue)]
    public float? Duration { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }

    public List<Guid>? EmployeesGroupsIds { get; set; }
}

public class ItemUpdateDTO : BaseUpdateDTO
{
    [Range(1, (double)decimal.MaxValue)] public decimal? Price { get; set; }
    public  string? barcode { get; set; }

    public Guid? CategoryId { get; set; }
    
    public DiscountUpdateDTO? Discount { get; set; }

    public ItemState? State { get; set; }

    [StringLength(128, MinimumLength = 2)] public string? Name { get; set; }

    [MaxLength(1024)] public string? Description { get; set; }

    public string? Img { get; set; }
    [MaxLength(32)] public List<string>? Imgs { get; set; }
    
    [Range(0, float.MaxValue)]
    public float? Duration { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
    
    public List<Guid>? EmployeesGroupsIds { get; set; }
}
 public class ItemFilter : BaseFilter
{
    public Guid? CreatorId { get; set; }

    public CreationType? CreationType { get; set; }
    
    public ItemType? Type { get; set; }
    
    public ItemState? State { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinDiscountPercentage { get; set; }
    public decimal? MaxDiscountPercentage { get; set; }
    public decimal? MinDiscountAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }

    public float? MinDuration { get; set; }
    public float? MaxDuration { get; set; }

    public string? Name { get; set; }

    public List<Guid>? CategoriesIds { get; set; }
    
    public  string? barcode { get; set; }
    
}