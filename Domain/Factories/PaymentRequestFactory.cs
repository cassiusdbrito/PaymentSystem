using Microsoft.JSInterop.Infrastructure;
using PaymentSystem.Application.dto;
using PaymentSystem.Domain.Entities;

namespace PaymentSystem.Domain.Factories
{
    public class PaymentRequestFactory(PaymentFactory paymentFactory)
    {
        public PaymentRequest Create(PaymentRequestDto dto)
        {
            return new PaymentRequest(DateTime.Now, paymentFactory.Create(dto));
        }
    }
}
