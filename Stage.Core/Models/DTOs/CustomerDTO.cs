using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CustomerDTO : BaseDTO
{
    #region Auto

    public CreationType CreationType { get; set; }
    
    public Guid? CreatorId { get; set; }
    public string? CreatorName { get; set; }

    public string? Qr { get; set; }

    public CustomerWalletDTO? Wallet { get; set; }

    public GovernorateDTOSimplified? Governorate { get; set; }
    public CityDTOSimplified? City { get; set; }
    
    public string? Name { get; set; }
    
    public string? PhoneCountryCode { get; set; }
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }

    public Gender? Gender { get; set; }
    public CustomerType? Type { get; set; }
    
    public DateTime? Birthdate { get; set; }

    public List<CustomerTagDTOSimplified> Tags { get; set; }
    
    #endregion
    
    #region Manual
    public string Serial { get; set; }

    public DateTime? LastReservationDate { get; set; }
    public DateTime? LastPaymentDate { get; set; } = DateTime.UtcNow; //TODO-IMPLEMENT
    
    public int? CountInvoices { get; set; }
    
    public decimal? AmountPaid { get; set; }
    public decimal? AmountLeft { get; set; }
    #endregion
} 

public class CustomerDTOSimplified
{
    public Guid? Id { get; set; }
    
    public string? Qr { get; set; }
    
    public string? Name { get; set; }
    
    public string? PhoneCountryCode { get; set; }
    public string? Phone { get; set; }
    
    public string? Email { get; set; }
    
    public string? Notes { get; set; }
    
    public Gender? Gender { get; set; }
    
    public DateTime? Birthdate { get; set; }

    public List<CustomerTagDTOSimplified> Tags { get; set; }
}

public class CustomerDTOFrappe
{
    public string CustomerName { get; set; } // Map from Name
    public string CustomerType { get; set; } = "Individual"; // Default value
    public string CustomerGroup { get; set; } = "All Customer Groups"; // Default value
    public string Territory { get; set; } = "All Territories"; // Default value
    public string Email { get; set; } // Map from Email
    public string Phone { get; set; } // Map from Phone
}

public class CustomerFormDTO : BaseFormDTO
{
    public CustomerWalletDTO? Wallet { get; set; } = new CustomerWalletDTO();
    public ItemCategoryBelongsTo DepositBelongsTo { get; set; } = ItemCategoryBelongsTo.SALON;
    
    [JsonIgnore]
    [BindNever]
    public long Serial { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public CreationType CreationType { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public Guid CreatorId { get; set; }
    
    public Guid? GovernorateId { get; set; }
    public Guid? CityId { get; set; }
    
    [Required]
    [StringLength(128, MinimumLength = 2)]
    public string Name { get; set; }
    
    [MaxLength(4)]
    public string? PhoneCountryCode { get; set; }
    
    [MaxLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [MaxLength(1024)]
    public string? Notes { get; set; }
    
    [MaxLength(128)]
    public string? Img { get; set; }

    public Gender? Gender { get; set; }
    public CustomerType? Type { get; set; }= CustomerType.REGULAR;
    
    public DateTime? Birthdate { get; set; }

    public List<Guid>? TagsIds { get; set; }
}

public class CustomerUpdateDTO : BaseUpdateDTO
{
    public Guid? GovernorateId { get; set; }
    public Guid? CityId { get; set; }
    
    
    [StringLength(128, MinimumLength = 2)]
    public string? Name { get; set; }
    
    [StringLength(4)]
    public string? PhoneCountryCode { get; set; }
    
    [StringLength(16)]
    public string? Phone { get; set; }
    
    [StringLength(64, MinimumLength = 5)]
    public string? Email { get; set; }
    
    [StringLength(1024)]
    public string? Notes { get; set; }

    [MaxLength(128)]
    public string Img { get; set; }

    public Gender? Gender { get; set; }
    public CustomerType? Type { get; set; }
    
    public DateTime? Birthdate { get; set; }
    
    public List<Guid>? TagsIds { get; set; }
}

public class CustomerFilter : BaseFilter
{
    public Guid? CreatorId { get; set; }
    public string? CreatorName { get; set; }

    public Guid? GovernorateId { get; set; }
    public string? GovernorateName { get; set; }
    
    public Guid? CityId { get; set; }
    public string? CityName { get; set; }
    
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Gender? Gender { get; set; }
    public CustomerType? Type { get; set; }
    
    public DateTime? MinBirthdate { get; set; }
    public DateTime? MaxBirthdate { get; set; }

    public string? NameOrPhone { get; set; }
}
public class CheckCustomerDebtDTO
{
    public Guid CustomerId { get; set; }
    public bool HasDebt { get; set; } = false;
    public decimal DebtAmount { get; set; } = 0;
    public List<CartDTOSimplified> Carts { get; set; } = new List<CartDTOSimplified>();
}
