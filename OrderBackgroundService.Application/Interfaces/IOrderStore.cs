using OrderBackgroundService.Domain.Entities;

namespace OrderBackgroundService.Application.Interfaces
{
    public interface IOrderStore
    {
        void Add(Order order);
        IEnumerable<Order> GetAll();
        Order? GetById(Guid id);
    }
}
