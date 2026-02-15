using Microsoft.AspNetCore.Mvc;
using OrderBackgroundService.Application.Interfaces;
using OrderBackgroundService.Domain.Entities;

namespace OrderBackgroundService.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderQueue _queue;
        private readonly IOrderStore _store;

        public OrdersController(
            IOrderQueue queue,
            IOrderStore store)
        {
            _queue = queue;
            _store = store;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            var order = new Order(request.TotalAmount);

            await _queue.EnqueueAsync(order);

            return Accepted(new { order.Id, order.StatusName });
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _store.GetAll();

            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var order = _store.GetById(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        public class CreateOrderRequest
        {
            public decimal TotalAmount { get; set; }
        }
    }
}
