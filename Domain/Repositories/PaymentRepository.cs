using PaymentSystem.Data;
using PaymentSystem.Data.Entites;

namespace PaymentSystem.Domain.Repositories
{
    public class PaymentRepository(PaymentSystemDbContext dbContext)
    {
        public async Task<Payment?> ForId(Guid id)
        {
            var payment = await dbContext.Payments.FindAsync(id);

            if (payment is null)
                return null;

            return payment;
        }
        public async Task Save(PaymentSystem.Domain.Entities.Payment payment)
        {
            dbContext.Payments.Add(new Payment
            {
                Id = payment.Id,
                Amount = payment.Amount,
                Status = payment.Status.Value,
                PayingAgent = payment.PayingAgent.Name,
                Payee = payment.Payee.Name
            });

            await dbContext.SaveChangesAsync();
        }

        public async Task Update(Guid id, PaymentSystem.Domain.Entities.Payment updated)
        {
            var payment = await ForId(id);

            if (payment is null)
            {
                Console.WriteLine($"Payment with id {id} not found");
                return;
            }

            payment.Status = updated.Status.Value;

            await dbContext.SaveChangesAsync();
        }
    }
}
