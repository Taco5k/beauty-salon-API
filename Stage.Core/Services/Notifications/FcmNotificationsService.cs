#define STOP_REAL_NOTIFICATIONS

using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Services.Notifications;

public class FcmNotificationsService : INotificationsService
{
    private readonly MasterDbContext _context;

    public FcmNotificationsService(MasterDbContext context)
    {
        _context = context;
    }

    public Task<Response<PagedList<NotificationDTO>>> GetAll(NotificationsFilter filter)
    {
        throw new NotImplementedException();
    }

    public async Task Send(NotificationForm form)
    {
        #if false
        if (!form.ActorId.IsNullOrZeros())
            await _context.EnsureEntityExists<User>(form.ActorId.Value, "Actor", "المرسل");
        await _context.EnsureEntitiesIdsExists<User>(form.NotifiersIds, "Notifier", "المرسل له");
        
        var tasks = form.Channels
            .Select(channel => FirebaseMessaging.DefaultInstance.SendAsync(new Message()
            {
                Topic = channel,
                Notification = new Notification()
                {
                    Title = "TODO title",
                    Body = "TODO body"
                }
            }))
            .ToList();

        await Task.WhenAll(tasks);
        #endif
    }
}