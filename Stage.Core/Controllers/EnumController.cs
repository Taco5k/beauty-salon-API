using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Controllers;


namespace Structure.Controllers
{

    [AllowAnonymous]
    public class EnumController : BaseController
    {
    
        [HttpGet("GetEnums")]
        public IActionResult GetEnums()
        {
            var enums = Assembly.GetAssembly(typeof(EnumController))
                ?.GetTypes()
                .Where(type => type.IsEnum)
                .Select(type => new
                {
                    type.Name,
                    Values = Enum.GetValues(type)
                        .Cast<Enum>()
                        .Select(value => new
                        {
                            Name = value.ToString(),
                            Value = Convert.ToInt32(value) // Convert to numeric value
                        })
                })
                .ToList();

            return Ok(new { Enums = enums });
        }
    }
}