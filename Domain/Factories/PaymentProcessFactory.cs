using PaymentSystem.Application.Events;
using PaymentSystem.Domain.Entities;

namespace PaymentSystem.Domain.Factories
{
    public class PaymentProcessFactory
    {
        public PaymentProcess Create(PaymentProcessEvent e)
        {
            return new PaymentProcess(e.PaymentId);
        }
    }
}
