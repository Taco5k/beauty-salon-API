using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Services.Notifications;

public interface INotificationsService
{
    Task Send(NotificationForm form);
    
    Task<Response<PagedList<NotificationDTO>>> GetAll(NotificationsFilter filter);

    Task<Response<int>> NumOfUnseenNotifications(Guid notifierId);

    Task SwitchSeen(Guid id);
    Task SwitchOpened(Guid id);

    Task SetAllSeen(Guid notifierId);
    Task SetAllOpened(Guid notifierId);

    Task EnsureNotifierOwnsNotification(Guid notifierId, Guid notificationId);

}