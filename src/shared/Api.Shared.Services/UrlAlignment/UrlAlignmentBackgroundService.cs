using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Api.Shared.Services.UrlAlignment;

public class UrlAlignmentBackgroundService<TMigration>(
    TMigration migration,
    ILogger<UrlAlignmentBackgroundService<TMigration>> logger) : BackgroundService
    where TMigration : IUrlAlignmentMigration
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeSpan.FromDays(1);
            try
            {
                var updated = await migration.MigrateAsync(stoppingToken);
                logger.LogInformation("API URL alignment completed. Updated {Count} records.", updated);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "API URL alignment failed and will be retried.");
                delay = TimeSpan.FromMinutes(5);
            }

            await Task.Delay(delay, stoppingToken);
        }
    }
}
