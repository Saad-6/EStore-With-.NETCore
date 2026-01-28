using EStore.Interfaces;

namespace EStore.Services;

public class AbandonedPaymentCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AbandonedPaymentCleanupService> _logger;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(5); // Run every 5 minutes
    private readonly int _orderExpiryMinutes = 3; // Cancel orders older than 30 minutes

    public AbandonedPaymentCleanupService(
        IServiceProvider serviceProvider,
        ILogger<AbandonedPaymentCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Abandoned Payment Cleanup Service started");

        // Wait a bit before starting to ensure app is fully initialized
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                    var logRepository = scope.ServiceProvider.GetRequiredService<ILogRepository>();

                    var cancelledCount = await orderRepository.CancelAbandonedPaymentsAsync(_orderExpiryMinutes);

                    if (cancelledCount > 0)
                    {
                        _logger.LogInformation($"Abandoned Payment Cleanup: Cancelled {cancelledCount} orders");
                        await logRepository.LogAsync($"Abandoned Payment Cleanup: Cancelled {cancelledCount} orders");
                    }
                }

                await Task.Delay(_cleanupInterval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Expected when stopping the service
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Abandoned Payment Cleanup Service");

                using (var scope = _serviceProvider.CreateScope())
                {
                    var logRepository = scope.ServiceProvider.GetRequiredService<ILogRepository>();
                    await logRepository.LogAsync($"Error in Abandoned Payment Cleanup Service: {ex.Message}");
                }

                // Continue running even if one iteration fails
                await Task.Delay(_cleanupInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Abandoned Payment Cleanup Service stopped");
    }
}
