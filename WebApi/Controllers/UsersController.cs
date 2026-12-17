using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Text.Json;
//using Service;
using AutoMapper;
using DTOs;



namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        // GET: api/<Users>

        IUserServic usersService ;
        IMapper mapper;

        public UsersController(IUserServic usersService, IMapper mapper)
        {
            this.usersService = usersService;
            this.mapper = mapper;
        }

       [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<UserDtoGet>> Post([FromBody] UserDtoPost postUser)
        {
            var user = await usersService.AddUser(mapper.Map<User>(postUser));
            return CreatedAtAction(nameof(Get), new { id = user.Id }, mapper.Map<UserDtoGet>(user));

        }


        [HttpPost("Login")]
        public ActionResult<UserDtoGet> Post([FromBody] LoginUser loginUser)
        {

            User user = usersService.GetUser(loginUser);
            if (user == null)
                return NotFound();
            return Ok(mapper.Map<UserDtoGet>(user));

        }

        // PUT api/<Users>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserDtoPost  userUpdate)
        {
               var user = mapper.Map<User>(userUpdate);
                 user.Id = id;
                 await usersService.UpdateUser(id, user);
                 return Ok();

        }
    }
}
