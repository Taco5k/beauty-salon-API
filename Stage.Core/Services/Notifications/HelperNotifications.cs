using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services.Notifications;

public interface IHelperNotifications
{
    Task Send_Dummy();

    Task Send_NewInvoice(Guid cartId);
}
public class HelperNotifications : IHelperNotifications
{
    private readonly INotificationsService _notificationsService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly MasterDbContext _context;

    public HelperNotifications(INotificationsService notificationsService, IHttpContextAccessor httpContextAccessor, MasterDbContext context)
    {
        _notificationsService = notificationsService;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public async Task Send_Dummy()
    {
        var notificationForm = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            Type = NotificationType.DUMMY,

            Title = $"This is a dummy notification sent at {DateTime.UtcNow}",
            Content = $"This is a dummy notification content sent at {DateTime.UtcNow}",
        };
        notificationForm.NotifiersIds.AddRange(await _context.Users
            .Where(e => !e.IsDeleted)
            .Select(e => e.Id)
            .ToListAsync());

        await _notificationsService.Send(notificationForm);
    }

    public async Task Send_NewInvoice(Guid cartId)
    {
        var msgData = await _context.Carts
            .Where(e => e.Id == cartId)
            .Select(e => new
            {
                serial = "0000"
            })
            .FirstOrDefaultAsync();

        var form = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            NotifiersIds = await _context.Users
                .Where(e => !e.IsDeleted)
                .Select(e => e.Id).ToListAsync(),

            Type = NotificationType.NEW_INVOICE,
            Tags = [NotificationTag.CART],
            HelperIdType = NotificationHelperIdType.CART,

            Title = "There's a new invoice",
            Content = "There's a new invoice content"
        };
    }
}