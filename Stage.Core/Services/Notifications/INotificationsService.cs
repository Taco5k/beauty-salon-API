using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Services.Notifications;

public interface INotificationsService
{
    Task<Response<PagedList<NotificationDTO>>> GetAll(NotificationsFilter filter);
    
    Task Send(NotificationForm form);
}