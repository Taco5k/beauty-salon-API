using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CartDTO : BaseDTO
{
    #region Auto
    public CustomerDTOSimplified? Customer { get; set; }
    public UserDTOSimplified? UserWhoSetInovoiced { get; set; }

    public DiscountDTO Discount { get; set; }

    public string? Serial { get; set; }

    public CartState? State { get; set; }

    public decimal? PricePaid { get; set; }
    public decimal? PriceTotal { get; set; }

    public List<CartItemDTO>? Items { get; set; }
    
    public DateTime? DateOfClosed { get; set; }
    public DateTime? DateOfInvoice { get; set; }
    public DateTime? DateOfCompleted { get; set; }
    #endregion
    
    #region Manual
    public decimal? PriceOriginal { get; set; }
    public decimal? PriceFinal { get; set; }
    
    public bool HasItemsBelongsToBoth { get; set; }

    #endregion
} 

public class CartDTOSimplified
{
    #region Auto
    public Guid? Id { get; set; }

    public string? Serial { get; set; }
    
    public CartState? State { get; set; }
    
    public decimal? PricePaid { get; set; }
    public decimal? PriceTotal { get; set; }

    public List<CartItemDTO>? Items { get; set; } = new List<CartItemDTO>();
    public DateTime? DateOfInvoice { get; set; }
    #endregion

    #region Manual
  
    #endregion
}

public class CartDTOFrappeInvoice
{
    public string CustomerId { get; set; } // The Frappe Customer ID
    public List<CartDTOFrappeInvoiceItem> Items { get; set; } = new List<CartDTOFrappeInvoiceItem>(); // List of items
}

public class CartDTOFrappeInvoiceItem
{
    public string ItemCode { get; set; } // Frappe Item ID
    public int Qty { get; set; } // Quantity of the item
    public decimal Rate { get; set; } // Price per unit
}


public class CartFormDTO : BaseFormDTO
{
    [BindNever] [JsonIgnore] public DiscountFormDTO Discount { get; set; } = new DiscountFormDTO();
    
    [BindNever]
    [JsonIgnore]
    public long? Serial { get; set; }
    
    public Guid? CustomerId { get; set; }
    public CustomerFormDTO? NewCustomer { get; set; }
}
public class CartUpdateDTO : BaseUpdateDTO
{
  
    [JsonIgnore]
    [BindNever]
    public Guid? ActorId { get; set; }
    [JsonIgnore]
    [BindNever]
    public Guid? CustomerId { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public Guid Id { get; set; }
    
    [BindNever] [JsonIgnore] public DiscountUpdateDTO? Discount { get; set; } = new DiscountUpdateDTO();
    public List<CartItemFormDTO> Items { get; set; } = new List<CartItemFormDTO>();

    [BindNever]
    [JsonIgnore]
    public bool IsRequestingToRemoveOrAddItems =>
        Items.Any(e => e.Id == null);
}

public class CartFilter : BaseFilter
{
    public Guid? ItemId { get; set; }
    
    public Guid? EmployeeId { get; set; }
    public Guid? DoctorId { get; set; }
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    
    public List<CustomerType>? CustomerTypes { get; set; }
    
    public long? Serial { get; set; }
    
    public List<CartState>? States { get; set; }

    public List<Guid>? ItemsIds { get; set; }


    public decimal? MinPricePaid { get; set; }
    public decimal? MaxPricePaid { get; set; }
    public decimal? MinPriceTotal { get; set; }
    public decimal? MaxPriceTotal { get; set; }
    
    public decimal? MinDiscountPercentage { get; set; }
    public decimal? MaxDiscountPercentage { get; set; }
    public decimal? MinDiscountAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }

    public DateTime? MinDateOfInvoice { get; set; }
    public DateTime? MaxDateOfInvoice { get; set; }

    public bool? IsEmpty { get; set; }
    public bool SortByDateOfInvoice { get; set; } = false;
    
    public List<ItemCategoryBelongsTo>? BelongsTo { get; set; }
    
    public bool HasAnyParentPropertySet()
    {
        var parentType = typeof(CartFilter);
        var properties = parentType.GetProperties();

        string[] excludedProps = new[] { nameof(SortByDateOfInvoice),nameof(PageNumber),nameof(PageSize) };

        foreach (var prop in properties)
        {
            if (excludedProps.Contains(prop.Name))
                continue;

            var value = prop.GetValue(this);
            if (value != null)
            {
              

                return true;
            }
        }

        return false;
    }

}

public class CartActionForm
{
    [JsonIgnore]
    [BindNever]
    public Guid Id { get; set; }
    
    [JsonIgnore]
    [BindNever]
    public Guid? ActorId { get; set; }
    
    [Required]
    public CartAction Action { get; set; }

    [Range(0, (double)decimal.MaxValue)]
    public decimal? AmountToPay { get; set; }

    [Range(0, (double)decimal.MaxValue)] public decimal? AmountToPayByWallet { get; set; } = 0;

    public DiscountUpdateDTO? Discount { get; set; }
    public bool? SendWhatsAppNotificationForSetInvoice { get; set; } = false;
    public DateTime? DateOfInvoice { get; set; }
}

public class CartActionFormValidator : AbstractValidator<CartActionForm>
{
    public CartActionFormValidator()
    {
        RuleFor(e => e.AmountToPay)
            .NotNull()
            .When(e => e.Action == CartAction.PAY);
    }
}

public class InvoiceExcelFilter 
{
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
}


public enum CartAction
{
    SET_TO_INVOICE = 1,
    PAY = 2
}