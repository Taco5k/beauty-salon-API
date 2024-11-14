using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ItemCategoryDTO : BaseDTO
{
    #region Auto
    public ItemCategoryDTOSimplified? Parent { get; set; }
    
    public UserDTOSimplified? Creator { get; set; }

    public int? Depth { get; set; }
    
    public string? Name { get; set; }
    
    public string? ColorHex { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    #endregion
    
    #region Manual
    #endregion
}

public class ItemCategoryDTOSimplified
{
    public Guid? Id { get; set; }
    public int? Depth { get; set; }
    public string? Name { get; set; }
    public string? ColorHex { get; set; }
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
}


public class ItemCategoryFormDTO : BaseFormDTO
{
    [JsonIgnore]
    [BindNever]
    public Guid? CreatorId { get; set; }

    public Guid? ParentId { get; set; }
    
    [Required] public int? Depth { get; set; }

    [Required]
    [StringLength(128,MinimumLength = 2)]
    public string Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
}

public class ItemCategoryFormValidator : AbstractValidator<ItemCategoryFormDTO>
{
    public ItemCategoryFormValidator()
    {
        RuleFor(e => e.ParentId)
            .NotNull()
            .NotEmpty()
            .When(e => e.Depth != 0);
    }
}

public class ItemCategoryUpdateDTO : BaseUpdateDTO
{
    [StringLength(128,MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(7, MinimumLength = 7)]
    public string? ColorHex { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
}

public class ItemCategoryFilter : BaseFilter
{
    public Guid? ParentId { get; set; }

    public int? Depth { get; set; }
    
    public string? Name { get; set; }

    public bool? IsRoot { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }
}