using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Services;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services.Notifications;

namespace Stage.Core.Controllers;

/// <summary>
/// Retrieve your notifications, and set them as seen, not implemented yet.
/// </summary>
public class NotificationsController : BaseController
{
    private readonly INotificationsService _notificationsService;

    public NotificationsController(INotificationsService notificationsService)
    {
        _notificationsService = notificationsService;
    }

    #region Read
    //TODO-COMPLETE the rest of the common endpoints
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<Response<PagedList<NotificationDTO>>>> GetAll([FromQuery] NotificationsFilter filter)
    {
        filter.NotifierId = CurId;
        return Ok(await _notificationsService.GetAll(filter));
    }
    #endregion
}