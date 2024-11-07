using AutoMapper;
using AutoMapper.QueryableExtensions;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Services.Notifications;

public class SignalRNotificationsService : INotificationsService
{
    private readonly MasterDbContext _context;
    private readonly IMapper _mapper;

    public SignalRNotificationsService(MasterDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public Task Send(NotificationForm form)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<PagedList<NotificationDTO>>> GetAll(NotificationsFilter filter)
    {
        var dtos = await _context.Notifications
            .WhereBaseFilter(filter)
            
            .Where(e => filter.ActorId == null || e.ActorId == filter.ActorId)
            .Where(e => filter.NotifierId == null || e.NotifierId == filter.NotifierId)
            
            .Where(e => filter.Type == null || e.Type == filter.Type)
            .Where(e => filter.Tag == null || e.Tags.Contains(filter.Tag.Value))
            
            .Where(e => filter.IsSeen == null || e.IsSeen == filter.IsSeen)
            .Where(e => filter.IsOpened == null || e.IsOpened == filter.IsOpened)
            
            .Where(e => filter.HelperId == null || e.HelperId == filter.HelperId)
            
            .OrderByCreationDate()
            .ProjectTo<NotificationDTO>(_mapper.ConfigurationProvider)
            .Paginate(filter);

        return new Response<PagedList<NotificationDTO>>(dtos, null, 200);
    }

    public Task<Response<int>> NumOfUnseenNotifications(Guid notifierId)
    {
        throw new NotImplementedException();
    }

    public Task SwitchSeen(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task SwitchOpened(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task SetAllSeen(Guid notifierId)
    {
        throw new NotImplementedException();
    }

    public Task SetAllOpened(Guid notifierId)
    {
        throw new NotImplementedException();
    }

    public Task EnsureNotifierOwnsNotification(Guid notifierId, Guid notificationId)
    {
        throw new NotImplementedException();
    }
}