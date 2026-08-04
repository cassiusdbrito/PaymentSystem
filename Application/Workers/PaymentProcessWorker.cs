using PaymentSystem.Application.Queues;
using PaymentSystem.Application.Services;

namespace PaymentSystem.Application.Workers
{
    public class PaymentProcessWorker(
        PaymentProcessQueue paymentProcessQueue,
        IServiceScope serviceScope
        ) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var paymentProcessService = serviceScope.ServiceProvider.GetRequiredService<PaymentProcessorService>();
                try
                {
                    var paymentProcessEvent = await paymentProcessQueue.DequeueAsync(stoppingToken);
                    await paymentProcessService.Process(paymentProcessEvent);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing payment: {ex.Message}");
                }
            }
        }
    }
}
