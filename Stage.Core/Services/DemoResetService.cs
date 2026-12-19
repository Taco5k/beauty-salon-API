using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Helpers;

namespace Stage.Core.Services;

/// <summary>
/// Public demo only: every night at 03:00 Baghdad time (00:00 UTC) wipe all data
/// and seed it again, so the demo always looks fresh whatever visitors did to it.
/// </summary>
public class DemoResetService(IServiceScopeFactory scopeFactory, ILogger<DemoResetService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var nextRun = now.Date.AddDays(1);
            await Task.Delay(nextRun - now, stoppingToken);

            try
            {
                await ResetAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Nightly demo reset failed");
            }
        }
    }

    private async Task ResetAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MasterDbContext>();

        logger.LogInformation("Nightly demo reset started");
        await ResetDemoDataAsync(db, ct);
        logger.LogInformation("Nightly demo reset finished");
    }

    /// <summary>Wipes every table (keeps the migrations history) and seeds the demo again.</summary>
    public static async Task ResetDemoDataAsync(MasterDbContext db, CancellationToken ct = default)
    {
        await db.Database.ExecuteSqlRawAsync("""
            DO $$
            DECLARE t record;
            BEGIN
                FOR t IN SELECT tablename FROM pg_tables
                         WHERE schemaname = 'public' AND tablename <> '__EFMigrationsHistory'
                LOOP
                    EXECUTE format('TRUNCATE TABLE %I CASCADE', t.tablename);
                END LOOP;
            END $$;
            """, ct);

        await new DemoSeeder(db).SeedAsync(ct);
    }
}
