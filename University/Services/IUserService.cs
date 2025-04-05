using System.Security.Claims;
using University.DTO;

namespace University.Services
{
    public interface IUserService
    {
        public Task<TokenResponseDTO> LoginUser(UserLoginDTO user);
        public Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user);
        public Task Logout(string? token, ClaimsPrincipal user);
    }
}
