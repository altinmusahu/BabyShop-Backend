using BabyShop.Domain.Utils.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BabyShop.CommonApi.BackgroundServices;

/// <summary>
/// Sends the queued e-mails of paid orders, so that a payment never waits for an e-mail, and then the alerts of variants that are back
/// in stock. Looking at the stock here covers every way it can go up: deliveries, returns, cancelled orders and changes by hand
/// </summary>
public class OrderEmailBackgroundService(IServiceScopeFactory scopeFactory, ILogger<OrderEmailBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan IntervalAfterError = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var interval = Interval;

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();

                await scope.ServiceProvider.GetRequiredService<IOrderEmailService>().SendDueEmails(stoppingToken);
                await scope.ServiceProvider.GetRequiredService<IStockAlertService>().SendDueAlerts(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // Never ends the loop: an exception here would stop the whole API
                logger.LogError(exception, "The queued e-mails could not be sent");
                interval = IntervalAfterError;
            }

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
