namespace Stage.Core.Models.DTOs;

public class PaymentEntryFrappeDTO
{
    public FrappeDocStatus Docstatus { get; set; } = FrappeDocStatus.SUBMITTED;
    
    public string Series { get; set; } = "ACC-PAY-.YYYY.";
    public string PaymentType { get; set; } = "Receive";
    public string PaidFromAccountCurrency { get; set; } = "IQD";
    public string PartyType { get; set; } = "Customer";
    
    public string PaidFrom { get; set; } = "1311 - مدينون - S";
    public string PaidTo { get; set; } = "1655 - القاصة - S";
    
    public string PostingDate { get; set; }
    public string Party { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ReceivedAmount { get; set; }

    public PaymentEntryFrappeDTO(string party, decimal paidAmount)
    {
        PostingDate = DateTime.UtcNow.ToString("yyy-MM-dd");
        Party = party;
        PaidAmount = paidAmount;
        ReceivedAmount = PaidAmount;
    }
}

public enum FrappeDocStatus
{
    SUBMITTED = 1
}