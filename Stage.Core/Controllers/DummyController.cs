using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Null;

namespace Stage.Core.Controllers;

#if true
/// <summary>
/// Used mainly by backend developers for testing, please don't bother with it
/// </summary>
public class DummyController : BaseController
{
    private readonly MasterDbContext _context;

    public DummyController(MasterDbContext context)
    {
        _context = context;
    }

    [HttpPost("test-erp-token")]
    public async Task<IActionResult> Test()
    {
        await FrappeClient.TestToken();
        return Ok();
    }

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

    [Authorize]
    [HttpGet("notsent")]
    public async Task<IActionResult> GetNotSent()
    {
        var sent = await _context.Users.Where(e => e.Id == CurId).Select(e => e.NotificationsSent).ToListAsync();
        var rec = await _context.Users.Where(e => e.Id == CurId).Select(e => e.NotificationsReceived).ToListAsync();
        return Ok((sent, rec));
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