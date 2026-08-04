using PaymentSystem.Application.Events;
using PaymentSystem.Application.Queues;
using PaymentSystem.Domain.Factories;
using PaymentSystem.Domain.Repositories;

namespace PaymentSystem.Application.Services
{
    public class PaymentRequestService(
        PaymentRequestFactory paymentRequestFactory,
        PayeeFactory payeeFactory,
        PayingAgentFactory payingAgentFactory,
        PaymentRequestRepository paymentRequestRepository,
        PaymentRepository paymentRepository)
    {
        public async Task<PaymentValidateEvent> ProcessRequest(PaymentRequestEvent paymentRequestEvent)
        {
            var paymentRequest = paymentRequestFactory.Create(paymentRequestEvent.PaymentRequestDto);


            await paymentRequestRepository.Save(paymentRequest);
            await paymentRepository.Save(paymentRequest.Payment);


            return new PaymentValidateEvent(
                paymentRequestEvent.TraceId,
                paymentRequest.Payment.Id,
                DateTime.Now,
                payeeFactory.Create(paymentRequestEvent.PaymentRequestDto),
                payingAgentFactory.Create(paymentRequestEvent.PaymentRequestDto),
                paymentRequestEvent.PaymentRequestDto.Amount);
        }
    }
}
