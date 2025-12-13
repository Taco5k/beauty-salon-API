using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Null;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

#if true
/// <summary>
/// Used mainly by backend developers for testing, please don't bother with it
/// </summary>
public class DummyController : BaseController
{
    private readonly MasterDbContext _context;
    private readonly ICustomersService _customersService;
    private readonly IItemsService _itemsService;
    private readonly IEmployeesService _employeesService;
    private readonly IQrSenderService _qrSenderService;
    private readonly DataChatService _chatService;

    
    public DummyController(MasterDbContext context, ICustomersService customersService, IItemsService itemsService, IEmployeesService employeesService, IQrSenderService qrSenderService,DataChatService chatService)
    {
        _context = context;
        _customersService = customersService;
        _itemsService = itemsService;
        _employeesService = employeesService;
        _qrSenderService = qrSenderService;
        _chatService = chatService;
    }
    [HttpPost("Prompt")]
    public async Task<ActionResult> Ask(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserQuery))
        {
            return BadRequest("User query cannot be empty.");
        }

        var response = await _chatService.GetStatisticsResponse(request.UserQuery);
        
        return Ok(response);
    }

    [HttpPost("test-sms")]
    public async Task<IActionResult> TestSms(string to, string path)
    {
        await _qrSenderService.Test(to, path);
        return Ok();
    }
    

    [HttpPost("sync-customers")]
    public async Task<IActionResult> SyncCustomers()
    {
        await _customersService.SyncAll();
        return Ok();
    }
    
    [HttpPost("sync-items")]
    public async Task<IActionResult> SyncItems()
    {
        await _itemsService.SyncAll();
        return Ok();
    }
    
    // [HttpPost("sync-employees")]
    // public async Task<IActionResult> SyncEmployees()
    // {
    //     await _employeesService.SyncAll();
    //     return Ok();
    // }
    //
    // [HttpPost("test-erp-token")]
    // public async Task<IActionResult> Test()
    // {
    //     await FrappeClient.TestToken();
    //     return Ok();
    // }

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

  //  [Authorize]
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