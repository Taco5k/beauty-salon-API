using Stage.Core.Extensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services.Notifications;

public interface IHelperNotifications
{
    Task Send_Dummy();
}
public class HelperNotifications : IHelperNotifications
{
    private readonly INotificationsService _notificationsService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HelperNotifications(INotificationsService notificationsService, IHttpContextAccessor httpContextAccessor)
    {
        _notificationsService = notificationsService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task Send_Dummy()
    {
        var notificationForm = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            Type = NotificationType.DUMMY,

            Title = $"This is a dummy notification sent at {DateTime.UtcNow}",
            Content = $"This is a dummy notification content sent at {DateTime.UtcNow}",
            
            RolesToIncludeAllTheirUsers = Enum.GetValues<StaticRole>().ToList()
        };

        await _notificationsService.Send(notificationForm);
    }
}
