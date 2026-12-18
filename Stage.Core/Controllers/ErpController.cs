using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.ActionFilters;

namespace Stage.Core.Controllers;


[ApiController]
[Route("/api/erp/")]
[AllowAnonymous]
[TypeFilter(typeof(ErpTokenActionFilter))]
public class ErpController : ControllerBase
{
    [HttpGet("test")]
    public async Task<IActionResult> Test() => Ok("Hey");
}