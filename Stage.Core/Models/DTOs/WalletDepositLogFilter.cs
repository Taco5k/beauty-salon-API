using Stage.Core.Data.Migrations;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class WalletDepositLogFilter : BaseFilter
{
    public Guid? CustomerId { get; set; }
    public List<ItemCategoryBelongsTo>? BelongsTo { get; set; }
    public bool? IsAdvancedPayment { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}