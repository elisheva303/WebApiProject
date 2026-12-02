using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Text.Json;
//using Service;
using Repositories.Models;



namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        // GET: api/<Users>

        IUserServic usersService ;

        public UsersController(IUserServic usersService)
        {
            this.usersService = usersService;
        }

       [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User postUser)
        {
             postUser=await usersService.AddUser(postUser);
            return CreatedAtAction(nameof(Get), new { id = postUser.Id }, postUser);
        }


        [HttpPost("Login")]
        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UsersController> in the constructor and call it here
        public ActionResult<User> Post([FromBody] LoginUser loginUser)
        {

            User user = usersService.GetUser(loginUser);
            if (user == null)
                return NotFound();
            return Ok(user);

        }

        // PUT api/<Users>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] User userUpdate)
        {
            await usersService.UpdateUser(id, userUpdate);
            return Ok();
        }
    }
}
