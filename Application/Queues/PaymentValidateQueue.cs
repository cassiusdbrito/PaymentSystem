using PaymentSystem.Application.Events;
using System.Threading.Channels;

namespace PaymentSystem.Application.Queues
{
    public class PaymentValidateQueue
    {
        private readonly Channel<PaymentValidateEvent> _queue;

        public PaymentValidateQueue()
        {
            _queue = Channel.CreateUnbounded<PaymentValidateEvent>();
        }

        public async Task EnqueueAsync(PaymentValidateEvent paymentValidateEvent)
        {
            await _queue.Writer.WriteAsync(paymentValidateEvent);
        }

        public async Task<PaymentValidateEvent> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
