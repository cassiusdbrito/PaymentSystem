using PaymentSystem.Domain.ValueObjects;
using System.Security.Cryptography.X509Certificates;

namespace PaymentSystem.Domain.Entities
{
    public class PaymentProcess
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Status? Status { get; private set; }
        public DateTime? StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }
        public string? Description { get; private set; }
        public Guid PaymentId { get; init; }

        public PaymentProcess(Guid paymentId)
        {
            PaymentId = paymentId;
        }

        public void Start()
        {
            Status = Status.InProgress();
            StartDate = DateTime.Now;
        }

        public void Finish()
        {
            Status = Status.Completed();
            EndDate = DateTime.Now;
        }

        public void Fail(string description)
        {
            Status = Status.Failed();
            EndDate = DateTime.Now;
            Description = description;
        }
    }
}
