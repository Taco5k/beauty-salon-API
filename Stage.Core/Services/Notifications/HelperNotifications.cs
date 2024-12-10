using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services.Notifications;

public interface IHelperNotifications
{
    Task Send_Dummy();

    Task Send_NewClosedCart(Guid cartid);
    
    Task Send_NewInvoice(Guid cartId);
    Task Send_NewSuspiciousInvoice(Guid cartId);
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

    public async Task Send_NewClosedCart(Guid cartId)
    {
        var msgData = await _context.Carts
            .Where(e => e.Id == cartId)
            .Select(e => new
            {
                serial = e.Serial,
                customerName = e.Customer.Name
            })
            .FirstOrDefaultAsync();

        var form = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            NotifiersIds = await _context.Users
                .Where(e => !e.IsDeleted)
                .Where(e => e.Role == StaticRole.REC)
                .Select(e => e.Id).ToListAsync(),

            Type = NotificationType.NEW_CLOSED_CART,
            Tags = [NotificationTag.CART],
            HelperIdType = NotificationHelperIdType.CART,

            Title = "There's a new closed cart",
            Content = $"Cart #{msgData.serial} for {msgData.customerName}"
        };
        await _notificationsService.Send(form);
    }

    public async Task Send_NewInvoice(Guid cartId)
    {
        var msgData = await _context.Carts
            .Where(e => e.Id == cartId)
            .Select(e => new
            {
                serial = e.Serial,
                customerName = e.Customer.Name
            })
            .FirstOrDefaultAsync();

        var form = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            NotifiersIds = await _context.Users
                .Where(e => !e.IsDeleted)
                .Where(e => e.Role == StaticRole.REC)
                .Select(e => e.Id).ToListAsync(),

            Type = NotificationType.NEW_INVOICE,
            Tags = [NotificationTag.CART],
            HelperIdType = NotificationHelperIdType.CART,

            Title = "There's a new invoice",
            Content = $"Invoice #{msgData.serial} for {msgData.customerName}"
        };
        await _notificationsService.Send(form);
    }

    public async Task Send_NewSuspiciousInvoice(Guid cartId)
    {
        var cart = await _context.GetById<Cart>(cartId);
        var shouldSendWarning = await _context.Carts
            .Where(e => !e.IsDeleted)
            .Where(e => e.CustomerId == cart.CustomerId)
            .Where(e => e.State == CartState.INVOICE)
            .AnyAsync();
        if (!shouldSendWarning)
            return;

        var msgData = await _context.Carts
            .Where(e => e.Id == cartId)
            .Select(e => new
            {
                serial = e.Serial,
                customerName = e.Customer.Name
            }).FirstOrDefaultAsync();
        
        var form = new NotificationForm()
        {
            ActorId = _httpContextAccessor.HttpContext.GetCurUserId(),
            NotifiersIds = await _context.Users
                .Where(e => !e.IsDeleted)
                .Where(e => e.Role == StaticRole.SUPER_ADMIN || e.Role == StaticRole.ADMIN)
                .Select(e => e.Id).ToListAsync(),

            Type = NotificationType.NEW_INVOICE_SUSPICIOUS,
            Tags = [NotificationTag.CART],
            HelperIdType = NotificationHelperIdType.CART,

            Title = "There's a new suspicious invoice",
            Content = $"Invoice #{msgData.serial} for {msgData.customerName}, this customer already has an unpaid invoice"
        };
        await _notificationsService.Send(form);
    }
}