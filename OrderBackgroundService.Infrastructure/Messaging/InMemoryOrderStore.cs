using OrderBackgroundService.Application.Interfaces;
using OrderBackgroundService.Domain.Entities;
using System.Collections.Concurrent;

namespace OrderBackgroundService.Infrastructure.Messaging
{
    public class InMemoryOrderStore : IOrderStore
    {
        private readonly ConcurrentDictionary<Guid, Order> _orders = new();

        public void Add(Order order)
        {
            _orders[order.Id] = order;
        }

        public IEnumerable<Order> GetAll() => _orders.Values;

        public Order? GetById(Guid id)
        {
            _orders.TryGetValue(id, out var order);
            return order;
        }
    }
}
