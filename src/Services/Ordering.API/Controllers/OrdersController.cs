using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.API.Features.Orders.Commands;
using Ordering.API.Features.Queries;
using Ordering.API.Models;

namespace Ordering.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<string>> CreateOrder([FromBody] CreateOrderCommand command)
        {
            var orderId = await mediator.Send(command);
            return CreatedAtAction(nameof(GetOrderById), new { id = orderId }, orderId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderById(string id)
        {
            var order = await mediator.Send(new GetOrderByIdQuery(id));
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetAllOrders()
        {
            var orders = await mediator.Send(new GetAllOrdersQuery());
            return Ok(orders);
        }
    }
}
