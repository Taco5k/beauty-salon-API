using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Stage.Core.Data;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace YourNamespace.Services;

public interface IInvoiceExcelService
{
    Task<(string file, string? error)> ExportInvoicesToExcel(List<string>? Fields,InvoiceExcelFilter filter);
    Task<(List<string> Fields, string? error)> GetFieldsNames();
}

public class InvoiceExcelService : IInvoiceExcelService
{
    private readonly MasterDbContext _context;
    private readonly IWebHostEnvironment _env;

    public InvoiceExcelService(MasterDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<(string file, string? error)> ExportInvoicesToExcel(List<string>? Fields,InvoiceExcelFilter filter)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        if (Fields == null|| Fields.Count == 0)
        {
            var (defaultFields, e) = await GetFieldsNames();
            if (e != null)
            {
                return (string.Empty, e);
            }
            Fields = defaultFields;
        }

        var invoices = await _context.Carts
            .Where(c =>
                !c.IsDeleted &&
                (c.State == CartState.UNPAID || c.State == CartState.COMPLETED ||
                 c.State == CartState.COMPLETED_BY_PARTIAL_PAYMENTS || c.State == CartState.INVOICE)&&
                c.DateOfInvoice.HasValue &&
                (filter.FromDate == null || c.DateOfInvoice >= filter.FromDate) &&
                (filter.ToDate == null || c.DateOfInvoice <= filter.ToDate))
            .Include(c => c.Customer)
            .Include(c => c.Items).ThenInclude(i => i.Item)
            .OrderByDescending(c => c.DateOfInvoice)
            .ToListAsync();

        var invoicesDto = invoices.Select(c => new InvoiceExcelDto
        {
            CustomerPhone = c.Customer?.Phone,
            CustomerName = c.Customer?.Name,
            PriceTotal = c.PriceTotal,
            Items = c.Items.Select(i => new CartItemExcel
            {
                ItemName = i.Item?.Name,
                Qty = i.Quantity
            }).ToList(),
            Date = c.DateOfInvoice != null ? DateOnly.FromDateTime(c.DateOfInvoice.Value) : null
        }).ToList();

        string fileName = $"Invoices_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        string attachmentsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments");

        if (!Directory.Exists(attachmentsDir))
        {
            Directory.CreateDirectory(attachmentsDir);
        }

        string filePath = Path.Combine(attachmentsDir, fileName);
        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Invoices");

            // Header
            for (int i = 0; i < Fields.Count; i++)
            {
                worksheet.Cells[1, i + 1].Value = Fields[i];
                worksheet.Column(i + 1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Data
            for (int i = 0; i < invoicesDto.Count; i++)
            {
                var invoice = invoicesDto[i];

                foreach (var field in Fields)
                {
                    int row = i + 2;
                    int col = Fields.IndexOf(field) + 1;

                    if (field == nameof(InvoiceExcelDto.Items))
                    {
                        var itemsText = string.Join(", ", invoice.Items.Select(x => $"{x.ItemName} (x{x.Qty})"));
                        worksheet.Cells[row, col].Value = itemsText;
                    }
                    else if (field == nameof(InvoiceExcelDto.PriceTotal))
                    {
                        worksheet.Cells[row, col].Value = Math.Round(invoice.PriceTotal ?? 0);
                    }
                    else
                    {
                        PropertyInfo property = invoice.GetType().GetProperty(field);
                        var value = property?.GetValue(invoice);
                        worksheet.Cells[row, col].Value = value?.ToString();
                    }
                }
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Reduce width of Items column specifically
            int itemsColIndex = Fields.IndexOf(nameof(InvoiceExcelDto.Items)) + 1;
            if (itemsColIndex > 0)
            {
                worksheet.Column(itemsColIndex).Width = 30; // You can set this to a smaller number if needed
            }

            using (var stream = File.Create(filePath))
            {
                await package.SaveAsAsync(stream);
            }
        }

        string relativeFilePath = Path.Combine("Attachments", fileName);
        return (relativeFilePath, null);
    }

    public async Task<(List<string> Fields, string? error)> GetFieldsNames()
    {
        var type = typeof(InvoiceExcelDto);
        var properties = type.GetProperties();
        var fields = properties.Select(p => p.Name).ToList();
        return (fields, null);
    }
}

public class InvoiceExcelDto
{
    public decimal? PriceTotal { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public List<CartItemExcel> Items { get; set; } = new List<CartItemExcel>();
    public DateOnly? Date { get; set; }
}

public class CartItemExcel
{
    public int? Qty { get; set; }
    public string? ItemName { get; set; }
}
