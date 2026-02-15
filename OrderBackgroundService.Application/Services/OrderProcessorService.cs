using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderBackgroundService.Application.Interfaces;

namespace OrderBackgroundService.Application.Services
{
    public class OrderProcessorService : BackgroundService
    {
        private readonly IOrderQueue _queue;
        private readonly IOrderStore _store;
        private readonly ILogger<OrderProcessorService> _logger;

        public OrderProcessorService(
            IOrderQueue queue,
            IOrderStore store,
            ILogger<OrderProcessorService> logger)
        {
            _queue = queue;
            _store = store;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Order Processor Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var order = await _queue.DequeueAsync(stoppingToken);

                if (order != null)
                {
                    try
                    {
                        _logger.LogInformation("Processing order {OrderId}", order.Id);

                        // Simulate order processing
                        await Task.Delay(2000, stoppingToken);

                        if (order.TotalAmount <= 0)
                        {
                            throw new InvalidOperationException("Order total amount must be greater than zero.");
                        }

                        order.MarkAsPaid();
                        _store.Add(order);

                        _logger.LogInformation("Order {OrderId} processed successfully.", order.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing order {OrderId}", order.Id);

                        order.MarkAsFailed();
                        _store.Add(order);
                    }
                }
            }
        }
    }
}
