using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrderService orderService;

        public OrdersController(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async  Task<ActionResult<Order>> Get(int id)
        {
            //Is the result of GetOrderById awaited here? The assignment asks for async/await in every method
            return Ok(orderService.GetOrderById(id));
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        { 
            order  = await orderService.AddOrder(order);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }
        

    }
}
