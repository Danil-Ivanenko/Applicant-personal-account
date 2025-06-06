using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyLib.DTO;
using MyLib.Extensions;
using System.Threading.Channels;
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
        public async Task<IActionResult> Login(UserLoginDTO user)
        {
            return Ok(await _userService.LoginUser(user));
        }

        [HttpPost("entrant-register")]
        public async Task<IActionResult> EntrantRegister(EntrantRegisterDTO user)
        {
            return Ok(await _userService.RegisterEntrant(user));
        }

        //[HttpPost("logout")]
        //[Authorize]
        //public async Task<IActionResult> Logout()
        //{
        //    await _userService.Logout(HttpContext.GetTokenAsync("access_token").Result, User);

        //    return Ok();
        //}


        [HttpPost("refresh-token")]
        public async Task<IActionResult> refreshToken(RefreshTokenDTO token)
        {
            return Ok(await _userService.RefreshToken(token));
        }


        [HttpPut("entrant-change-profile")]
        [Authorize(Roles = "Entrant")]

        public async Task<IActionResult> entrantChangeProfile(EntrantProfileChangeDTO changes)
        {
            return Ok(await _userService.EditEntrantProfile(User, changes, HttpContext.getToken()));
        }

        [HttpGet("my-entrant-profile")]
        [Authorize(Roles = "Entrant")]

        public async Task<IActionResult> GetMyEntrantProfile()    
        {
            return Ok(await _userService.GetMyEntrantProfile(User, HttpContext.getToken()));
        }

        [HttpGet("my-manager-profile")]
        [Authorize(Roles = "Manager,MainManager")]

        public async Task<IActionResult> GetMyManagerProfile()
        {
            return Ok(await _userService.GetMyManagerProfile(User));
        }

        [HttpPut("manager-change-profile")]
        [Authorize(Roles = "Manager,MainManager")]

        public async Task<IActionResult> ChangeMyManagerProfile(ManagerProfileChangeDTO changes)
        {
            return Ok(await _userService.ChangeMyManagerProfile(User, changes));
        }

        [HttpPut("manager-change-entrant-profile/{id}")]
        [Authorize(Roles = "Manager,MainManager,Admin")]

        public async Task<IActionResult> ManagerChangeEnrantProfile([FromRoute] Guid id, EntrantProfileChangeByManagerDTO changes)
        {
            return Ok(await _userService.ManagerChangeEnrantProfile(User, id, changes, HttpContext.getToken()));
        }

        [HttpGet("manager-get-entrant-profile/{id}")]
        [Authorize(Roles = "Manager,MainManager,Admin")]

        public async Task<IActionResult> ManagerGetEnrantProfile([FromRoute] Guid id)
        {
            return Ok(await _userService.ManagerGetEntrantProfile(id, HttpContext.getToken()));
        }

        [HttpGet("get-managers")]
        [Authorize(Roles = "MainManager,Admin")]

        public async Task<IActionResult> GetManagers([FromQuery] bool? onlyMainManagers)
        {
            return Ok(await _userService.GetManagers(onlyMainManagers));
        }

        [HttpPost("admin-create-manager")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateManagers(AdminCreateManagerDTO create)
        {
            return Ok(await _userService.AdminCreateManager(create, HttpContext.getToken()));
        }

        [HttpPut("admin-change-manager/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminChangeManager(Guid id, AdminChangeManagerDTO change)
        {
            return Ok(await _userService.AdminChangeManager(id, change));
        }

        [HttpDelete("admin-delete-manager/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDeleteManager(Guid id)
        {
            await _userService.DeleteManager(id, HttpContext.getToken());
            return Ok();
        }
    }
}
