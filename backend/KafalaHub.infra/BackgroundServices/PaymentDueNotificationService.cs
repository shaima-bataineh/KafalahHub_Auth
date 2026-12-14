using KafalaHub.Core.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KafalaHub.infra.BackgroundServices;

public class PaymentDueNotificationService(
    IServiceScopeFactory scopeFactory,
    ILogger<PaymentDueNotificationService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var notificationService =
                    scope.ServiceProvider.GetRequiredService<INotificationService>();

                await notificationService.CreatePaymentDueNotificationsAsync();

                logger.LogInformation("Payment due notifications checked successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while creating payment due notifications.");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
