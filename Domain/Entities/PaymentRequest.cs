using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Entities
{
    public class PaymentRequest
    {
        public PaymentRequest(DateTime requestedAt, Payment payment)
        {
            RequestedAt = requestedAt;
            Payment = payment;
        }

        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime RequestedAt { get; init; }
        public Payment Payment { get; init; }
    }
}
