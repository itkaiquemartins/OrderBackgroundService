using OrderBackgroundService.Application.Interfaces;
using OrderBackgroundService.Domain.Entities;
using System.Threading.Channels;

namespace OrderBackgroundService.Infrastructure.Messaging
{
    public class InMemoryOrderQueue : IOrderQueue
    {
        private readonly Channel<Order> _queue = Channel.CreateUnbounded<Order>();

        public ValueTask EnqueueAsync(Order order)
            => _queue.Writer.WriteAsync(order);

        public ValueTask<Order> DequeueAsync(CancellationToken cancellationToken)
            => _queue.Reader.ReadAsync(cancellationToken);
    }
}
