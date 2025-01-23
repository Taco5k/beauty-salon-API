using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Stage.Core.Helpers;

namespace Stage.Core.ActionFilters;

public class ErpTokenActionFilter : IActionFilter
{
    private readonly string _token;
    public ErpTokenActionFilter()
    {
        _token = ConfigProvider.config["Frappe:Token"];
    }
    
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("erp-token", out var providedToken))
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized: Missing erp-token." });
            return;
        }

        if (providedToken != _token)
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized: Invalid erp-token." });
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        return;
    }
}