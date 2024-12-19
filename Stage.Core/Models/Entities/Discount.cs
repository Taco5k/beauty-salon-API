namespace Stage.Core.Models.Entities;

public class Discount : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    public decimal Percentage { get; set; } = 0;
    public decimal Amount { get; set; } = 0;
    #endregion
    
    #region Non-Functional
    #endregion
    
    #region Many-To-N
    #endregion

    #region Helper Methods

    public decimal Calculate(decimal originalPrice) =>
        (Amount == 0 ? originalPrice : Amount) * (1 - Percentage);

    #endregion
}