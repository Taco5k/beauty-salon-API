using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.ActionFilters;
using Stage.Core.Data;
using Stage.Core.Helpers;

namespace Stage.Core.Controllers;

/// <summary>
/// Enums and other global helper endpoints
/// </summary>
public class GlobalController : BaseController
{
    private readonly MasterDbContext _context;

    public GlobalController(MasterDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Check if email is taken for a better UX
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    /// </remarks>
    [HttpGet("is-email-taken/{email}")]
    public async Task<ActionResult<Response<bool>>> IsEmailTaken(string email)
    {
        bool x = await _context.Users.AnyAsync(e => e.Email == email);
        return Ok(x);
    }

    /// <summary>
    /// Retrieves a dict of all the backend enums
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    ///
    /// Notes:
    /// - Will be dropped in prod env.
    /// </remarks>
    [HttpGet("enums")]
    public Dictionary<string, dynamic> GetEnums()
    {
        var enums = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type => type.IsEnum)
            .ToList();

        var result = new Dictionary<string, dynamic>();

        foreach (var e in enums)
        {
            var values = Enum.GetValues(e);
            var valuesList = new List<dynamic>();
            foreach (var value in values)
            {
                valuesList.Add(new
                {
                    Name = Enum.GetName(e, value),
                    Value = Convert.ToInt32(value) // Use Convert.ToInt32 to get the actual enum value
                });
            }

            try
            {
                result.Add(e.Name, valuesList);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        return result;

    }

}