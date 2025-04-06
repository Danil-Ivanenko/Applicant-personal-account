using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyLib.DTO;
using System.Threading.Channels;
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

        [HttpPost("login")]
        public async Task<IActionResult> Get(UserLoginDTO user)
        {
            return Ok(await _userService.LoginUser(user));
        }

        [HttpPost("entrant-register")]
        public async Task<IActionResult> entrantRegister(EntrantRegisterDTO user)
        {
            return Ok(await _userService.RegisterEntrant(user));
        }
        
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _userService.Logout(HttpContext.GetTokenAsync("access_token").Result, User);

            return Ok();
        }
        [HttpPut("entrant-change-profile")]
        [Authorize(Roles = "Entrant")]
        //[CheckTokenLife]
        public async Task<IActionResult> entrantChangeProfile(EntrantProfileChangeDTO changes)
        {
            return Ok(await _userService.EditEntrantProfile(User, changes));
        }

        [HttpGet("my-entrant-profile")]
        [Authorize(Roles = "Entrant")]
        //[CheckTokenLife]
        public async Task<IActionResult> GetMyEntntProfile(EntrantProfileChangeDTO changes)
        {
            return Ok(await _userService.EditEntrantProfile(User, changes));
        }

        [HttpGet("my-manager-profile")]
        [Authorize(Roles = "Manager,MainManager,Admin")]
        //[CheckTokenLife]
        public async Task<IActionResult> GetMyManagerProfile(EntrantProfileChangeDTO changes)
        {
            return Ok(await _userService.EditEntrantProfile(User, changes));
        }

        [HttpPut("manager-change-profile")]
        [Authorize(Roles = "Manager,MainManager,Admin")]
        //[CheckTokenLife]
        public async Task<IActionResult> ChangeMyManagerProfile(ManagerProfileChangeDTO changes)
        {
            return Ok(await _userService.ChangeMyManagerProfile(User, changes));
        }

        [HttpGet("manager-change-entrant-profile")]
        [Authorize(Roles = "Manager,MainManager,Admin")]
        //[CheckTokenLife]
        public async Task<IActionResult> ManagerChangeEnrantProfile([FromQuery] Guid entrantId, EntrantProfileChangeByManagerDTO changes)
        {
            return Ok(await _userService.ManagerChangeEnrantProfile(entrantId, changes));
        }

    }
}
