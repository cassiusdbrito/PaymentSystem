using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Status Status { get; set; }
        public double Amount { get; init; }
        public PayingAgent PayingAgent { get; init; }
        public Payee Payee { get; init; }

        public Payment(Status status, double amount, PayingAgent payingAgent, Payee payee)
        {
            Status = status;
            Amount = amount;
            PayingAgent = payingAgent;
            Payee = payee;
        }
    }
}
