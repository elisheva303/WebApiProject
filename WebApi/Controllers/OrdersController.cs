using AutoMapper;
using DTOs;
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
        IMapper mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async  Task<ActionResult<OrderDtoGet>> Get(int id)
        {
            var order = await orderService.GetOrderById(id);
            var orderDtoG=mapper.Map<Order,OrderDtoGet>(order); 
            return Ok(orderDtoG);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        { 
            order  = await orderService.AddOrder(order);
            var orderDtoP=mapper.Map< Order,OrderDtoPost>(order);
            return CreatedAtAction(nameof(Get), new { id = orderDtoP.orderId }, orderDtoP);
        }
        

    }
}
