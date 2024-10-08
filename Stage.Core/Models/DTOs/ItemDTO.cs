using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ItemDTO : BaseDTO
{
    #region Auto
    public UserDTOSimplified? Creator { get; set; }

    public ItemCreationType? CreationType { get; set; }

    public decimal? Price { get; set; }

    public string? Name { get; set; }
    public string? Description { get; set; }
    
    public string? Img { get; set; }
    public List<string>? Imgs { get; set; }

    public List<ItemTagDTOSimplified> Tags { get; set; }
    #endregion

    #region Manual

    #endregion
} 

public class ItemFormDTO : BaseFormDTO
{
    [JsonIgnore]
    [BindNever]
    public Guid? CreatorId { get; set; }

    [JsonIgnore]
    [BindNever]
    public ItemCreationType? CreationType { get; set; }
    
    
    [Required]
    [Range(1, (double)decimal.MaxValue)]
    public decimal Price { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [MaxLength(1024)]
    public string? Description { get; set; }

    public string? Img { get; set; }
    [MaxLength(32)]
    public List<string>? Imgs { get; set; }


    public List<Guid>? TagsIds { get; set; } = new List<Guid>();
}

public class ItemUpdateDTO : BaseUpdateDTO
{ 
     [Range(1, (double)decimal.MaxValue)]
     public decimal? Price { get; set; }
     
     [StringLength(128, MinimumLength = 2)]
     public string? Name { get; set; }
     
     [MaxLength(1024)]
     public string? Description { get; set; }
 
     public string? Img { get; set; }
     [MaxLength(32)]
     public List<string>? Imgs { get; set; }

     public List<Guid>? TagsIds { get; set; }
}

public class ItemFilter : BaseFilter
{
    public Guid? CreatorId { get; set; }

    public ItemCreationType CreationType { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public string? Name { get; set; }
}