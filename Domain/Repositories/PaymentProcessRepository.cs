using PaymentSystem.Data;
using PaymentSystem.Data.Entites;

namespace PaymentSystem.Domain.Repositories
{
    public class PaymentProcessRepository(PaymentSystemDbContext dbContext)
    {
        public async Task Save(PaymentSystem.Domain.Entities.PaymentProcess paymentProcess)
        {
            dbContext.PaymentProcesses.Add(new PaymentProcess
            {
                Id = paymentProcess.Id,
                PaymentId = paymentProcess.Id,
                Status = paymentProcess.Status!.Value,
                StartDate = paymentProcess.StartDate,
                EndDate = paymentProcess.EndDate,
                Description = paymentProcess.Description
            }); 
        }
    }
}
