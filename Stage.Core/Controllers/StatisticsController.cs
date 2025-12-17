using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Models.Entities;
using Stage.Core.Models.Statistics;

namespace Stage.Core.Controllers;

#if true
/// <summary>
/// Statistics, graphs, counts of various tables
/// </summary>
//[Authorize]
public class StatisticsController : BaseController
{
    private readonly MasterDbContext _context;
    private readonly DataChatService _chatService;

    public StatisticsController(MasterDbContext context, DataChatService chatService)
    {
        _context = context;
        _chatService = chatService;
    }
    
    /// <summary>
    /// Users
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
   // [Authorize(Roles = "super-admin,admin")]
    [HttpGet("users")]
    public async Task<ActionResult<Response<BaseStatisticsDTO<User>>>> Users([FromQuery] BaseStatisticsFilter filter)
    {
        var s = new BaseStatisticsDTO<User>();
        await s.AutoFill(_context, filter);

        return Ok(new Response<BaseStatisticsDTO<User>>(s, null, 200));
    }

    /// <summary>
    /// Reservations count over a month each day
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
   // [Authorize(Roles = "super-admin,admin")]
    [HttpGet("reservations")]
    public async Task<ActionResult<Response<ReservationsStatisticsDTO>>> Reservations(
        [FromQuery] ReservationsStatisticsFilter filter)
    {
        var dto = new ReservationsStatisticsDTO
        {
            Counts = new List<int>(new int[31]) // Max days in a month
        };

        var startOfMonth = new DateTime(filter.Year, filter.Month, 1);
        var daysInMonth = DateTime.DaysInMonth(filter.Year, filter.Month);

        for (int day = 1; day <= daysInMonth; day++)
        {
            var dateToCheck = startOfMonth.AddDays(day - 1);

            dto.Counts[day - 1] = await _context.Reservations
                .CountAsync(r => r.DateStart.Date == dateToCheck);
        }

        return Ok(new Response<ReservationsStatisticsDTO>(dto, null, 200));
    }
    [HttpPost("prompt")]
    public async Task<ActionResult> Ask(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserQuery))
        {
            return BadRequest("User query cannot be empty.");
        }

        var response = await _chatService.GetStatisticsResponse(request.UserQuery);
        
        return Ok(response);
    }

}
#endif