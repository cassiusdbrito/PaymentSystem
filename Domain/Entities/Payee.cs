using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Entities
{
    public class Payee : Person
    {
        public Email Email { get; set; }
        public Payee(string name, string personalId, Email email) : base(name, personalId)
        {
            Email = email;
        }
    }
}
