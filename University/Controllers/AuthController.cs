using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using University.DTO;
using University.Services;

namespace University.Controllers
{
    [ApiController]
    [Route("user")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        //[HttpPost("login")]
        //public async Task<TokenResponseDTO> Get(UserLoginDTO user)
        //{
        //    return Ok(await _userService.LoginUser(user));
        //}

        [HttpPost("entrant-register")]
        public async Task<IActionResult> entrantRegister(EntrantRegisterDTO user)
        {
            return Ok(await _userService.RegisterEntrant(user));
        }
    }
}
