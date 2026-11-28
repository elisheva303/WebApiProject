using Microsoft.AspNetCore.Mvc;
using Service;
using Zxcvbn;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        IPasswordService passwordService;

        public PasswordController(IPasswordService passwordService)
        {
            this.passwordService = passwordService;
        }
        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string value)
        {
            return Ok(passwordService.GetPassword(value));

        }

    }
        
}
