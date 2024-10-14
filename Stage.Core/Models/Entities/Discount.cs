namespace Stage.Core.Models.Entities;

public class Discount : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    public decimal? Percentage { get; set; }
    public decimal? Amount { get; set; }
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    #endregion

    #region Helper Methods

    public decimal Calculate(decimal originalPrice) =>
        originalPrice * (1 - (Percentage ?? 0)) - (Amount ?? 0);

    #endregion
}
