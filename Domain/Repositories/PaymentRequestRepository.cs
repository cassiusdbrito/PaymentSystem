using PaymentSystem.Data;
using PaymentSystem.Domain.Entities;

namespace PaymentSystem.Domain.Repositories
{
    public class PaymentRequestRepository(PaymentSystemDbContext dbContext)
    {
        public async Task Save(PaymentRequest paymentRequest) 
        {
            dbContext.PaymentRequests.Add(new Data.Entites.PaymentRequest{
                Id = paymentRequest.Id,
                PaymentId = paymentRequest.Payment.Id,
                RequestDate = DateTime.Now
            });

            await dbContext.SaveChangesAsync();
        }
    }
}
