using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Models.Entities;

namespace Stage.Core.Data;

public static class MasterDbContextHelpersExtensions
{
    public static async Task<long> GetNextItemSerial(this MasterDbContext ctx)
    {
        var sysSettings = await SystemSettings.Get(ctx);

        var serial = sysSettings.SerialLastItem + 1;
        sysSettings.SerialLastItem = serial;

        ctx.Update(sysSettings);

        return serial;
    }
    public static async Task<long> GetNextCustomerSerial(this MasterDbContext ctx)
    {
        var sysSettings = await SystemSettings.Get(ctx);

        var serial = sysSettings.SerialLastCustomer + 1;
        sysSettings.SerialLastCustomer = serial;

        ctx.Update(sysSettings);

        return serial;
    }
    public static async Task<long> GetNextEmployeeSerial(this MasterDbContext ctx)
    {
        var sysSettings = await SystemSettings.Get(ctx);

        var serial = sysSettings.SerialLastEmployee + 1;
        sysSettings.SerialLastEmployee = serial;

        ctx.Update(sysSettings);

        return serial;
    }
    public static async Task<long> GetNextReservationSerial(this MasterDbContext ctx)
    {
        var sysSettings = await SystemSettings.Get(ctx);

        var serial = sysSettings.SerialLastReservation + 1;
        sysSettings.SerialLastReservation = serial;

        ctx.Update(sysSettings);

        return serial;
    }
    
    public static async Task<long> GetNextCartSerial(this MasterDbContext ctx)
    {
        var sysSettings = await SystemSettings.Get(ctx);

        var serial = sysSettings.SerialLastCart + 1;
        sysSettings.SerialLastCart = serial;

        ctx.Update(sysSettings);

        return serial;
    }
}