using PaymentSystem.Data;
using PaymentSystem.Data.Entites;
using PaymentSystem.Domain.ValueObjects;

namespace PaymentSystem.Domain.Repositories
{
    public class PaymentValidatorRepository(PaymentSystemDbContext dbContext)
    {
        public async Task Save(PaymentSystem.Domain.Entities.PaymentValidation paymentValidator)
        {
            dbContext.PaymentValidations.Add(new PaymentValidation
            {
                Id = paymentValidator.Id,
                Status = paymentValidator.Status!.Value,
                PaymentId = paymentValidator.PaymentId,
                StartDate = paymentValidator.StartedAt,
                EndDate = paymentValidator.FinishedAt
            });
            await dbContext.SaveChangesAsync();
        }
    }
}
