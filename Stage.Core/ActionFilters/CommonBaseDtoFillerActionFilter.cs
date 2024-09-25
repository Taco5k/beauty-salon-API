using Microsoft.AspNetCore.Mvc.Filters;
using Stage.Core.Models.DTOs;

namespace Stage.Core.ActionFilters;

public class CommonBaseDtoFillerActionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var baseForm = context
            .ActionArguments
            .Values
            .FirstOrDefault(e => e is BaseFormDTO) as BaseFormDTO;
        if (baseForm != null)
            baseForm.SetHttpContext(context.HttpContext);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    { }
}