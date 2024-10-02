using Microsoft.AspNetCore.Mvc;
using Stage.Core.Null;

namespace Stage.Core.Controllers;

#if true
/// <summary>
/// Used mainly by backend developers for testing, please don't bother with it
/// </summary>
public class DummyController : BaseController
{
    [HttpKhalid]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult Khalid()
    {
        return Ok(new
        {
            Jhin = "What is a God, without words to fear him?"
        });
    }

    [HttpFalih]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult Falih()
    {
        return Ok(new
        {
            Haaa = "Huh"
        });
    }
    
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