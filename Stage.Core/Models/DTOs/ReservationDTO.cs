using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class ReservationDTO : BaseDTO
{
    #region Auto
    public UserDTOSimplified? Creator { get; set; }

    public CustomerDTOSimplified? Customer { get; set; }

    public ItemDTOSimplified? Item { get; set; }

    public EmployeeDTOSimplified? Employee { get; set; }

    public string? Qr { get; set; }

    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public DateTime? DateWaiting { get; set; }
    public DateTime? DateProcessing { get; set; }
    public DateTime? DateDone { get; set; }
    public DateTime? DateCanceled { get; set; }
    public DateTime? DateConfirmed { get; set; }
    public DateTime? DateReached { get; set; }
    public DateTime? DateReachedLate { get; set; }
    public DateTime? DateNotReached { get; set; }
    public long? Duration { get; set; }
    
    public List<string>? Notes { get; set; }
    
    public bool? IsWedding { get; set; }

    public ReservationReferral? Referral { get; set; }
    
    public ItemCategoryBelongsTo? BelongsTo { get; set; }

    public ReservationState? State { get; set; }
    
    public DateTime? DateOfExit { get; set; }
    #endregion
    
    #region Manual
    public string? Serial { get; set; }
    #endregion
} 
public class ReservationDTOSimplified
{
    #region Auto
    public Guid? Id { get; set; }
    
    public CustomerDTOSimplified Customer { get; set; }

    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public long? Duration { get; set; }
    
    public List<string>? Notes { get; set; }
    
    public bool? IsWedding { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    #endregion
    
    #region Manual
    public string? Serial { get; set; }
    #endregion
} 

public class ReservationFormDTO : BaseFormDTO
{
    #region Internal
    [JsonIgnore]
    [BindNever]
    public long Serial { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public Guid CreatorId { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public DateTime? DateEnd { get; set; }
    #endregion

    #region External
    public Guid? CustomerId { get; set; }
    public CustomerFormDTO? NewCustomer { get; set; }

    public Guid? ItemId { get; set; }

    public Guid? EmployeeId { get; set; }
    
    [Required]
    public DateTime DateStart { get; set; }
    [Range(0, long.MaxValue)]
    public long? Duration { get; set; }

    [MaxLength(32)]
    public List<string>? Notes { get; set; }
    
    public bool? IsWedding { get; set; }
    
    public ReservationReferral? Referral { get; set; }
    
    public DateTime? DateOfExit { get; set; }

    public bool? SendSms { get; set; } = false;

    #endregion
}
public class ReservationFormValidator : AbstractValidator<ReservationFormDTO>
{
    public ReservationFormValidator()
    {
        RuleFor(e => e.NewCustomer)
            .NotNull().NotEmpty()
            .When(e => e.CustomerId == null);
        RuleFor(e => e.DateEnd)
            .GreaterThanOrEqualTo(e => e.DateStart)
            .When(e => e.DateEnd != null);
    }
}

public class ReservationFormBulkDTO
{
    #region Internal
    [JsonIgnore]
    [BindNever]
    public Guid CreatorId { get; set; }
    #endregion

    #region External
    public Guid? CustomerId { get; set; }
    public CustomerFormDTO? NewCustomer { get; set; }
    [Required]
    public List<ReservationFormBulkSingleItemDTO> Items { get; set; } = new List<ReservationFormBulkSingleItemDTO>();
    #endregion
}

public class ReservationFormBulkSingleItemDTO
{
    public Guid? ItemId { get; set; }
    
    public Guid? EmployeeId { get; set; }
    
    [Required] 
    public DateTime DateStart { get; set; }
    
    public DateTime? DateOfExit { get; set; }
    
    [Range(0, long.MaxValue)] 
    public long? Duration { get; set; }
    
    [MaxLength(32)] public List<string>? Notes { get; set; }

    public bool? IsWedding { get; set; }

    public bool? SendSms { get; set; } = false;
}

public class ReservationUpdateDTO : BaseUpdateDTO
{
    #region Internal
    [JsonIgnore]
    [BindNever]
    public Guid ActorId { get; set; }

    [JsonIgnore]
    [BindNever]
    public DateTime? DateOfEnd { get; set; }
    #endregion
    [JsonIgnore]
    [BindNever]
    public DateTime? DateEnd { get; set; }

    #region External
    public Guid? ItemId { get; set; }
    public Guid? EmployeeId { get; set; }
    
    public DateTime? DateStart { get; set; }
    [Range(0, long.MaxValue)]
    public long? Duration { get; set; }
    
    [MaxLength(32)]
    public List<string>? Notes { get; set; }
    
    public bool? IsWedding { get; set; }
    
    public DateTime? DateOfExit { get; set; }
    public Guid? CustomerId { get; set; }
    #endregion
}

public class ReservationFilter : BaseFilter
{
    public Guid? CreatorId { get; set; }
    public string? ItemName { get; set; }
    
    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    
    public Guid? ItemId { get; set; }
    public List<Guid>? ItemCategoryIds { get; set; }
    public int? ItemCategoryDepth { get; set; }

    public ItemCategoryBelongsTo? BelongsTo { get; set; }
    public ReservationState? State { get; set; }
    
    public DateTime? MinDateStart { get; set; }
    public DateTime? MaxDateStart { get; set; }
    
    public DateTime? MinDateEnd { get; set; }
    public DateTime? MaxDateEnd { get; set; }
    
    public bool? IsWedding { get; set; }
    
    public ReservationReferral? Referral { get; set; }

    #region Sorting
    public bool SortByStartDate { get; set; }
    public bool SortByEnd { get; set; }

    #endregion
}
public class ReservationCountFilter 
{
    public DateTime? MinDate { get; set; }
    public DateTime? MaxDate { get; set; }
    
}
public class ReservationActionForm
{
    [JsonIgnore]
    [BindNever]
    public Guid Id { get; set; }

    [JsonIgnore]
    [BindNever]
    public Guid ActorId { get; set; }
    
    public ReservationAction Action { get; set; }
}

public class EmployesReservationCountDTO
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public string? EmployeeColorHex { get; set; }
    public int Count { get; set; } = 0;
}
public class CategoriesReservationCountDTO
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string? CategoryColorHex { get; set; }
    public int Count { get; set; } = 0;
}


public enum ReservationAction
{
    CANCEL = 0,
    SET_WAITING = 2,
    SET_PROCESSING = 4,
    SET_DONE = 6
}