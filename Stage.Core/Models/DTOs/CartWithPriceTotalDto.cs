namespace Stage.Core.Models.DTOs;

public class CartWithPriceTotalDto
{
    public Guid? Id { get; set; }
    public decimal? PriceTotal { get; set; }
    public decimal? RemainingPrice { get; set; }
}