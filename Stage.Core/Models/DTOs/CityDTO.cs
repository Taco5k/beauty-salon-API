namespace Stage.Core.Models.DTOs;

public class CityDTO : BaseDTO
{
    #region Auto
    public GovernorateDTOSimplified? Governorate { get; set; }
    public string? Name { get; set; }
    #endregion
    
    #region Manual
    #endregion
}

public class CityDTOSimplified : BaseDTO
{
    public string? Name { get; set; }
    public GovernorateDTOSimplified? Governorate { get; set; }
}

public class CityFilter : BaseFilter
{
    public Guid? GovernorateId { get; set; }
    
    public string? Name { get; set; }
}
