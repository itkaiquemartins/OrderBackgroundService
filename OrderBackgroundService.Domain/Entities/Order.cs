using OrderBackgroundService.Domain.Enumerators;

namespace OrderBackgroundService.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }
        public string StatusName { get; private set; }

        public Order(decimal totalAmount)
        {
            Id = Guid.NewGuid();
            TotalAmount = totalAmount;
            Status = OrderStatus.Pending;

            UpdateStatusName();
        }

        public void MarkAsPaid()
        {
            Status = OrderStatus.Paid;
            UpdateStatusName();
        }

        public void MarkAsFailed()
        {
            Status = OrderStatus.Failed;
            UpdateStatusName();
        }

        private void UpdateStatusName()
        {
            StatusName = Enum.GetName<OrderStatus>(Status) ?? "Unknown";
        }
    }
}
