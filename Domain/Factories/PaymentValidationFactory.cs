using PaymentSystem.Application.Events;
using PaymentSystem.Domain.Entities;

namespace PaymentSystem.Domain.Factories
{
    public class PaymentValidationFactory
    {
        public PaymentValidation Create(PaymentValidateEvent e)
        {
            return new PaymentValidation(e.PaymentId);
        }
    }
}
