using PaymentSystem.Domain.Validators;

namespace PaymentSystem.Domain.ValueObjects
{
    public class Person
    {
        public string Name { get; init; }
        public string PersonalId { get; init; }
        public bool ValidId { get; init; }

        public Person(string name, string personalId)
        {
            Name = name;
            ValidId = PersonIdValidator.ValidId(personalId);
            PersonalId = personalId;
        }
    }
}
