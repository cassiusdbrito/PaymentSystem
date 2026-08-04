using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Entities
{
    public class PayingAgent : Person
    {
        public Email Email { get; set; }
        public PayingAgent(string name, string personalId, Email email) : base(name, personalId)
        {
            Email = email;
        }
    }
}
