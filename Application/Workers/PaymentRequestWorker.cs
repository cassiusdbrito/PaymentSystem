using PaymentSystem.Application.Queues;
using PaymentSystem.Application.Services;

namespace PaymentSystem.Application.Workers
{
    public class PaymentRequestWorker(
        PaymentRequestQueue paymentRequestQueue,
        PaymentValidateQueue paymentValidateQueue, 
        IServiceScope scope) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var paymentRequestService = scope.ServiceProvider.GetRequiredService<PaymentRequestService>();

                    var paymentRequestEvent = await paymentRequestQueue.DequeueAsync(stoppingToken);

                    var paymentValidateEvent = await paymentRequestService.ProcessRequest(paymentRequestEvent);

                    await paymentValidateQueue.EnqueueAsync(paymentValidateEvent);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing payment request: {ex.Message}");
                }
            }   
        }
    }
}
