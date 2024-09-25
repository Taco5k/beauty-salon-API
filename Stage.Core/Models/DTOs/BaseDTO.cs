using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Stage.Core.Models.DTOs;

public class CommonBaseDTO
{
    private HttpContext? _httpContext;

    public void SetHttpContext(HttpContext httpContext) =>
        _httpContext = httpContext;

    public HttpContext? GetHttpContext => _httpContext;
}
    
public class BaseDTO
{
    public Guid? Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}

public class BaseFormDTO : CommonBaseDTO
{
}

public class BaseUpdateDTO : CommonBaseDTO
{
    [JsonIgnore] public Guid Id { get; set; }
}

public class BaseFilter : CommonBaseDTO
{
    public Guid? Id { get; set; }
    
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public bool? IsDeleted { get; set; }
}