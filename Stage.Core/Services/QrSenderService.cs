using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IQrSenderService
{
    Task Test(string to, string? imgPath = null);
    Task SendReservationQr(Guid id);
}
public class QrSenderService : IQrSenderService
{
    private readonly MasterDbContext _context;
    private readonly string _baseUrl;

    public QrSenderService(MasterDbContext context)
    {
        _context = context;
        _baseUrl = ConfigProvider.config.GetSection("BaseUrl").Get<string>();
    }

    public async Task Test(string to, string? imgPath = null)
    {
        await TexaClient.Send(to, "Hi", imgPath);
    }

    public async Task SendReservationQr(Guid id)
    {
        await _context.EnsureEntityExists<Reservation>(id);
        
        var data = await _context.Reservations
            .Where(e => e.Id == id)
            .Select(e => new
            {
                name = e.Customer.Name,
                phone = e.Customer.Phone,
                date = e.DateStart,
                itemName = e.Item.Name,
                employeeName = e.Employee.Name
            })
            .FirstOrDefaultAsync();

        var msg = "تفاصيل حجز Stage Beauty Center" +
                  $"\nالاسم: {data.name}" +
                  $"\nرقم الهاتف: {data.phone}" +
                  $"\nالموعد: {data.date:D}" +
                  $"\nالمنتج\\الخدمة: {data.itemName}" +
                  $"\nمقدم الخدمة: {data.employeeName}";
        
        var qrImgPath = await QrGenerator.GenAndSaveQr(id.ToString());
        var path = $"{_baseUrl}/{qrImgPath}";
        await TexaClient.Send(data.phone, msg, path);
    }
}