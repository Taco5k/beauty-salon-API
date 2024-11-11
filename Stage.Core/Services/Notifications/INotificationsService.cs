using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Services.Notifications;

public interface INotificationsService
{
    #region Send
    Task Send(NotificationForm form);
    #endregion

    #region Read
    Task<Response<PagedList<NotificationDTO>>> GetAll(NotificationsFilter filter);

    Task<Response<int>> CountUnseenNotifications(Guid notifierId);
    #endregion

    #region Write
    Task SwitchSeen(Guid id);
    Task SwitchOpened(Guid id);

    Task SetAllSeen(Guid notifierId);
    Task SetAllOpened(Guid notifierId);
    #endregion

    Task EnsureNotifierOwnsNotification(Guid notifierId, Guid notificationId);
}