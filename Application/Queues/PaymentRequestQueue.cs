using PaymentSystem.Application.Events;
using System.Threading.Channels;

namespace PaymentSystem.Application.Queues
{
    public class PaymentRequestQueue
    {
        private readonly Channel<PaymentRequestEvent> _queue;

        public PaymentRequestQueue()
        {
            _queue = Channel.CreateUnbounded<PaymentRequestEvent>();
        }

        public async Task EnqueueAsync(PaymentRequestEvent paymentRequestEvent)
        {
            await _queue.Writer.WriteAsync(paymentRequestEvent);
        }

        public async Task<PaymentRequestEvent> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
