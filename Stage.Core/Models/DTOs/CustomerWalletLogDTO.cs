using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class CustomerWalletLogDTO : BaseDTO
{
    #region Auto
    public CustomerWalletDTO? Wallet { get; set; }
    public UserDTOSimplified? Actor { get; set; }
    public CartDTOSimplified? Cart { get; set; }

    public decimal? Amount { get; set; }
    public CustomerWalletLogAction Action { get; set; }
    #endregion
    
    #region Manual
    #endregion
} 

public class CustomerWalletLogFormDTO : BaseFormDTO
{
}

public class CustomerWalletLogUpdateDTO : BaseUpdateDTO
{
}

public class CustomerWalletLogFilter : BaseFilter
{
    #region Internal
    [BindNever]
    [JsonIgnore]
    public Guid? CustomerId { get; set; }
    #endregion
}
