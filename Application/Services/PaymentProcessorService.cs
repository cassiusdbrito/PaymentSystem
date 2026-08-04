using PaymentSystem.Application.Events;
using PaymentSystem.Application.Queues;
using PaymentSystem.Domain.Factories;
using PaymentSystem.Domain.Repositories;
using PaymentSystem.Semantic;

namespace PaymentSystem.Application.Services
{
    public class PaymentProcessorService(
        PaymentProcessFactory paymentProcessFactory,
        PaymentProcessRepository paymentProcessRepository,
        PaymentProcessor paymentProcessor)
    {
        public async Task Process(PaymentProcessEvent paymentProcessEvent)
        {
            var paymentProcess = paymentProcessFactory.Create(paymentProcessEvent);

            try
            {
                paymentProcess.Start();

                //lógica de processamento de um pagamento (?) rs
                await paymentProcessor.ProcessAsync();

                paymentProcess.Finish();
            }
            catch (Exception ex)
            {
                paymentProcess.Fail($"Payment Processing Failed: {ex.Message}");
                throw;
            }
            finally
            {
                await paymentProcessRepository.Save(paymentProcess);
            }
        }
    }
}
