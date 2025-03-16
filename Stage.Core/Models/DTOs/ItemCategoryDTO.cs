using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ItemCategoryDTO : BaseDTO
{
    #region Auto
    public List<ItemCategoryDTOSimplified> Parents { get; set; }
    public List<ItemCategoryDTOSimplified> Children { get; set; }
    
    public UserDTOSimplified? Creator { get; set; }
    public ItemCategoryDTOSimplified? Parent { get; set; }

    public int? Depth { get; set; }
    
    public string? Name { get; set; }
    
    public string? ColorHex { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion
    
    #region Manual
    public int? TotalReservations { get; set; }
    #endregion
}

public class ItemCategoryDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? ColorHex { get; set; }
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
}


public class ItemCategoryFormDTO : BaseFormDTO
{
    #region Internal
    [JsonIgnore]
    [BindNever]
    public Guid? CreatorId { get; set; }

    [JsonIgnore] [BindNever] public int? Depth { get; set; } = 0;

    [JsonIgnore]
    [BindNever]
    public List<ItemCategoryRelationFormDTO>? Parents { get; set; }
    [JsonIgnore]
    [BindNever]
    public List<ItemCategoryRelationFormDTO>? Children { get; set; }
    #endregion

    #region External

    public List<Guid>? ParentsIds { get; set; }
    public List<Guid>? ChildrenIds { get; set; }
    
    public Guid? ParentId { get; set; }
    
    [Required]
    [StringLength(128,MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion
}

public class ItemCategoryUpdateDTO : BaseUpdateDTO
{
    #region Internal
    [JsonIgnore]
    [BindNever]
    public List<ItemCategoryRelationFormDTO>? Parents { get; set; }
    [JsonIgnore]
    [BindNever]
    public List<ItemCategoryRelationFormDTO>? Children { get; set; }
    #endregion

    #region External
    public List<Guid>? ParentsIds { get; set; }
    public List<Guid>? ChildrenIds { get; set; }
    
    [StringLength(128,MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    public bool? ShowInReservationsCountStats { get; set; } = false;

    #endregion
}

public class ItemCategoryFilter : BaseFilter
{
    public Guid? ParentId { get; set; }
    public int? Depth { get; set; }
    
    public string? Name { get; set; }

    public bool? IsRoot { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }

    public bool? IncludeTotalReservations { get; set; }
}