using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;

namespace Stage.Core.Data;

public static class MasterDbContextHelpersExtensions
{
    public static async Task<long> GetNextItemSerial(this MasterDbContext ctx)
    {
        return 69;
        
        var lastSerial = await ctx.Items
            .OrderBy(e => e.CreatedAt)
            .Select(e => e.Serial)
            .FirstOrDefaultAsync();

        return (long)(lastSerial.HasValue
            ? lastSerial + 1
            : 0);
    }
}