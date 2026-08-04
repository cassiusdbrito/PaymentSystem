using PaymentSystem.Application.Events;
using System.Threading.Channels;

namespace PaymentSystem.Application.Queues
{
    public class PaymentProcessQueue
    {
        private readonly Channel<PaymentProcessEvent> _queue;

        public PaymentProcessQueue()
        {
            _queue = Channel.CreateUnbounded<PaymentProcessEvent>();
        }

        public async Task EnqueueAsync(PaymentProcessEvent paymentProcessEvent)
        {
            await _queue.Writer.WriteAsync(paymentProcessEvent);
        }

        public async Task<PaymentProcessEvent> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
