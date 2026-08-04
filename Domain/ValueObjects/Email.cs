using PaymentSystem.Domain.Validators;

namespace PaymentSystem.Domain.ValueObjects
{
    public class Email
    {
        public string Value { get; init; }
        public bool Isvalid { get; init; }
        public Email(string value)
        {
            Value = value;
            Isvalid = EmailValidator.IsValidEmail(value);
        }
    }
}
