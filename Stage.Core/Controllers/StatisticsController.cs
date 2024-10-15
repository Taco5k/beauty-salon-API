using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Models.Statistics;

namespace Stage.Core.Controllers;

#if false
/// <summary>
/// Statistics, graphs, counts of various tables
/// </summary>
[Authorize]
public class StatisticsController : BaseController
{
    private readonly MasterDbContext _context;

    public StatisticsController(MasterDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Users
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
    [Authorize(Roles = "super-admin,admin")]
    [HttpGet("users")]
    public async Task<ActionResult<Response<BaseStatisticsDTO<User>>>> Users([FromQuery] BaseStatisticsFilter filter)
    {
        var s = new BaseStatisticsDTO<User>();
        await s.AutoFill(_context, filter);

        return Ok(new Response<BaseStatisticsDTO<User>>(s, null, 200));
    }
}
#endif