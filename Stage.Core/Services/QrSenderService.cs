using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IQrSenderService
{
    Task Test(string to, string? imgPath = null);
    Task SendReservationQr(Guid id);
    Task SendInvoiceQr(Guid id);
    Task SendCustomerQr(Guid id);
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
                phone = e.Customer.PhoneCountryCode + e.Customer.Phone,
                date = e.DateStart,
                itemName = e.Item.Name,
                employeeName = e.Employee.Name,
                customerId = e.CustomerId
            })
            .FirstOrDefaultAsync();

        var msg = "تفاصيل حجز Stage Beauty Center" +
                  $"\nالاسم: {data.name}" +
                  $"\nرقم الهاتف: {data.phone}" +
                  $"\nالموعد: {data.date:D}" +
                  $"\nالمنتج\\الخدمة: {data.itemName}" +
                  $"\nمقدم الخدمة: {data.employeeName}";
        
        var qrImgPath = await QrGenerator.GenAndSaveQr(data.customerId.ToString());
        var path = $"{_baseUrl}/{qrImgPath}";
        await TexaClient.Send(data.phone, msg, path);
    }

    public async Task SendInvoiceQr(Guid id)
    {
        await _context.EnsureEntityExists<Cart>(id);

        var data = await _context.Carts
            .Include(e => e.Items)
            .ThenInclude(e => e.Item)
            .Where(e => e.Id == id)
            .Select(e => new
            {
                name = e.Customer.Name,
                items = e.Items.Select(i => new
                {
                    itemName = i.Item.Name,
                    quantity = i.Quantity,
                    unitPrice = i.Item.Price,
                    finalPrice = i.GetFinalPrice()
                }).ToList(),
                phone = e.Customer.PhoneCountryCode + e.Customer.Phone
            }).FirstOrDefaultAsync();

        if (data == null)
        {
            throw new Exception("Cart not found.");
        }

        var msg = "فاتورة" +
                  $"\nالاسم: {data.name}" +
                  $"\nالعناصر:" +
                  $"\n---";

        foreach (var item in data.items)
        {
            msg += $"\n{item.itemName} - الكمية: {item.quantity} - السعر: {item.unitPrice:C} - السعر النهائي: {item.finalPrice:C}";
        }

        msg += "\n---";
        
        await TexaClient.Send(data.phone, msg);
    }

    public async Task SendCustomerQr(Guid id)
    {
        await _context.EnsureEntityExists<Customer>(id);
        
        var data = await _context.Customers
            .Where(e => e.Id == id)
            .Select(e => new
            {
                name = e.Name,
                serial = e.Serial,
                phone = e.PhoneCountryCode + e.Phone,
            })
            .FirstOrDefaultAsync();

        var msg = "الملف التعريفي الخاص بك" +
                  $"\nالاسم: {data.name}" +
                  $"\nرقم الهاتف: {data.phone}" +
                  $"\nالتسلسل: {data.serial}";
        
        var qrImgPath = await QrGenerator.GenAndSaveQr(id.ToString());
        var path = $"{_baseUrl}/{qrImgPath}";
        await TexaClient.Send(data.phone, msg, path);
    }
}