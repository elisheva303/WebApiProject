using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService usersService;
        private readonly IMapper mapper;
        private readonly ILogger<UsersController> logger;

        public UsersController(IUserService usersService, IMapper mapper, ILogger<UsersController> logger)
        {
            this.usersService = usersService;
            this.mapper = mapper;
            this.logger = logger;
        }

        // GET api/<Users>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDtoGet>> Get(int id)
        {
            User? user = await usersService.GetUserById(id);
            if (user == null)
                return NotFound();
            return Ok(mapper.Map<UserDtoGet>(user));
        }

        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<UserDtoGet>> Post([FromBody] UserDtoPost postUser)
        {
            var user = await usersService.AddUser(mapper.Map<User>(postUser));
            return CreatedAtAction(nameof(Get), new { id = user.Id }, mapper.Map<UserDtoGet>(user));
        }

        // POST api/<Users>/Login
        //The assignment asks controller actions to use DTOs (for example LoginUserDto), not the type LoginUser from the Entities project
        [HttpPost("Login")]
        public async Task<ActionResult<UserDtoGet>> Post([FromBody] LoginUser loginUser)
        {
            User? user = await usersService.GetUser(loginUser);
            if (user == null)
            {
                logger.LogWarning("Failed login attempt");
                return NotFound();
            }

            logger.LogInformation("User {UserId} logged in", user.Id);
            return Ok(mapper.Map<UserDtoGet>(user));
        }

        // PUT api/<Users>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserDtoPost userUpdate)
        {
            var user = mapper.Map<User>(userUpdate);
            user.Id = id;
            await usersService.UpdateUser(id, user);
            return Ok();
        }
    }
}
