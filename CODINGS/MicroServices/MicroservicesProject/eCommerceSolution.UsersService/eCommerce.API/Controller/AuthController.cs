using eCommerce.Core.DTO;
using eCommerce.Core.IServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IHostEnvironment env;

        public AuthController(IUserService userService, IHostEnvironment env)
        {
            this.userService = userService;
            this.env = env;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO register)
        {
            


            if(register is null)
            {
                return BadRequest("Invalid request");
            }
            AuthenticationResponseDTO? authResp= await this.userService.Register(register);
            if(authResp is null)
            {
                return BadRequest("Invalid data");
            }
            return Ok(authResp);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO login)
        {
            if(login is null)
            {
                return Unauthorized("Invalid Data");
            }
            AuthenticationResponseDTO? auth =await this.userService.Login(login);
            if (auth is null)
            {
                return Unauthorized("Invalid Data");
            }
            return Ok(auth);
        }

    }
}
