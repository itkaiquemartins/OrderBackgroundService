using OrderBackgroundService.Domain.Entities;

namespace OrderBackgroundService.Application.Interfaces
{
    public interface IOrderQueue
    {
        ValueTask EnqueueAsync(Order order);
        ValueTask<Order> DequeueAsync(CancellationToken cancellationToken);
    }
}
