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
}