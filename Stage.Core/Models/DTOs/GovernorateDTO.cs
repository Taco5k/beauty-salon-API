namespace Stage.Core.Models.DTOs;

public class GovernorateDTO : BaseDTO
{
    #region Auto
    public Guid? Id { get; set; }
    public string Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
}

public class GovernorateDTOSimplified
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
}

public class GovernorateFilter : BaseFilter
{
    public string? Name { get; set; }
}