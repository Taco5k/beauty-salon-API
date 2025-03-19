using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Services;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services.Notifications;

namespace Stage.Core.Controllers;

/// <summary>
/// Retrieve your notifications, and set them as seen/opened
/// </summary>
public class NotificationsController : BaseController
{
    private readonly INotificationsService _notificationsService;
    private readonly IHelperNotifications _helperNotifications;

    public NotificationsController(INotificationsService notificationsService, IHelperNotifications helperNotifications)
    {
        _notificationsService = notificationsService;
        _helperNotifications = helperNotifications;
    }

    #region Read
    /// <summary>
    /// Retrieves a paged list of your notifications
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Notes:
    /// - `notifierId` is enforced is equal your user Id.
    ///
    /// Connect to SignalR
    /// ---
    /// ```
    ///     const connection = new signalR.HubConnectionBuilder()
    ///         .withUrl("baseUrl/hubs/master", {
    ///             accessTokenFactory: () => token
    ///         })
    ///         .configureLogging(signalR.LogLevel.Information)
    ///         .build();
    /// ```
    ///
    /// Guide
    /// ---
    /// DUMMY = 69:
    /// - Sent to: `All`.
    /// - helperIdType: `NONE`.
    /// - Invoked when: calling the /api/notifications/dummy endpoint
    /// 
    /// NEW_INVOICE = 10:
    /// - Sent to: `Rec`.
    /// - helperIdType: `CART = 10`.
    /// - Invoked when: converting a cart state to `INVOICE`.
    /// 
    /// NEW_INVOICE_SUSPICIOUS = 12:
    /// - Sent to: `Super Admin` `Admin`.
    /// - helperIdType: `CART = 10`.
    /// - Invoked when: converting a cart state to `INVOICE` while the carts customer already has unpaid invoices
    /// 
    /// NEW_CLOSED_CART = 14:
    /// - Sent to: `Rec` .
    /// - helperIdType: `CART = 10`.
    /// - Invoked when: converting a cart to state `CLOSED`.
    /// </remarks>
   // [Authorize]
    [HttpGet]
    public async Task<ActionResult<Response<PagedList<NotificationDTO>>>> GetAll([FromQuery] NotificationsFilter filter)
    {
        filter.NotifierId = CurId;
        return Ok(await _notificationsService.GetAll(filter));
    }
    
    
    /// <summary>
    /// Returns the counr of your unseen notifications
    /// </summary>
    /// <remarks>
    /// Required Roles: `None`
    /// </remarks>
    [HttpGet("count-unseen")]
    public async Task<ActionResult<Response<string>>> NumOfUnseen() =>
        Ok(await _notificationsService.CountUnseenNotifications(CurId));
    #endregion

    #region Write
    /// <summary>
    /// Sends a notification to specified users and roles
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// </remarks>
   // [Authorize(Roles = "super-admin,admin")]
    [HttpPost]
    public async Task<IActionResult> Create([Required] [FromBody]NotificationForm form)
    {
        form.ActorId = CurId;
        return Ok();
    }
    
    /// <summary>
    /// Switch the seen boolean of your notification
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Notes:
    /// - If you tried to modify a notification that isn't yours you'd get a 400 even if you're an admin trying to modify external users notifications.
    /// </remarks>
  //  [Authorize]
    [HttpPut("{id}/switch-seen")]
    public async Task<IActionResult> SwitchSeen(Guid id)
    {
        await _notificationsService.EnsureNotifierOwnsNotification(CurId, id);
        await _notificationsService.SwitchSeen(id);
        return Ok();
    }

    /// <summary>
    /// Switch the opened boolean of your notification
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Notes:
    /// - If you tried to modify a notification that isn't yours you'd get a 400 even if you're an admin trying to modify external users notifications.
    /// </remarks>
   // [Authorize]
    [HttpPut("{id}/switch-opened")]
    public async Task<IActionResult> SwitchOpened(Guid id)
    {
        await _notificationsService.EnsureNotifierOwnsNotification(CurId, id);
        await _notificationsService.SwitchOpened(id);
        return Ok();
    }
    #endregion

    #region Dummy
    /// <summary>
    /// Sends a dummy notification to all users for testing
    /// </summary>
    /// <remarks>
    /// Required Roles: 'Super Admin'
    /// </remarks>
   // [Authorize(Roles = "super-admin")]
    [HttpPost("dummy")]
    public async Task<IActionResult> Dummy()
    {
        await _helperNotifications.Send_Dummy();
        return Ok();
    }
    #endregion
}