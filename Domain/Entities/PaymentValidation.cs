using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Entities
{
    public class PaymentValidation
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Status? Status { get; private set; }
        public DateTime? StartedAt { get; private set; }
        public DateTime? FinishedAt { get; private set; }
        public Guid PaymentId { get; init; }
        public string? Description { get; private set; }

        public PaymentValidation(Guid paymentId)
        {
            PaymentId = paymentId;
        }

        public void Start()
        {
            Status = Status.InProgress();
            StartedAt = DateTime.Now;
        }

        public void Finish()
        {
            Status = Status.Validated();
            FinishedAt = DateTime.Now;
        }

        public void Fail(string description)
        {
            Status = Status.Invalid();
            FinishedAt = DateTime.Now;
            Description = description;
        }
    }
}
 