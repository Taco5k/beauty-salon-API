using Microsoft.AspNetCore.Mvc;
using Stage.Core.Data;
using Stage.Core.Exceptions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

#if true
/// <summary>
/// Used mainly by backend developers for testing, please don't bother with it
/// </summary>
public class DummyController : BaseController
{
    [HttpGet("xml")]
    public IActionResult xml()
    {
        return Ok(new Foo());
    }

    [HttpGet("TestingDifferentCasesA")]
    public IActionResult CaseA() => Ok();
    [HttpGet("testing-different-cases-B")]
    public IActionResult CaseB() => Ok();
    [HttpGet("testingDifferentCasesC")]
    public IActionResult CaseC() => Ok();

    [HttpGet("fuck")]
    public IActionResult Fuck() => Ok();


}
#endif

public class Foo
{
    public int X { get; set; } = 10;

    public List<string> Y { get; set; } = new List<string>()
    {
        "Hey",
        "There"
    };
}