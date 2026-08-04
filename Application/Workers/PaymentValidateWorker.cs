using PaymentSystem.Application.Events;
using PaymentSystem.Application.Queues;
using PaymentSystem.Application.Services;

namespace PaymentSystem.Application.Workers
{
    public class PaymentValidateWorker(
        PaymentValidateQueue paymentValidateQueue,
        PaymentProcessQueue paymentProcessQueue,
        IServiceScope scope) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (stoppingToken.IsCancellationRequested)
            {
                var paymentValidateService = scope.ServiceProvider.GetRequiredService<PaymentValidateService>();

                try
                {
                    var paymentValidateEvent = await paymentValidateQueue.DequeueAsync(stoppingToken);

                    var paymentProcessEvent = await paymentValidateService.Validate(paymentValidateEvent);

                    await paymentProcessQueue.EnqueueAsync(paymentProcessEvent);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing payment validation: {ex.Message}"); 
                }
            }
        }
    }
}