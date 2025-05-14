using MyLib.DTO;
using System.Security.Claims;
using University.DTO;

namespace University.Services
{
    public interface IUserService
    {
        public Task<TokenResponseDTO> LoginUser(UserLoginDTO user);
        public Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user);
        public Task Logout(string? token, ClaimsPrincipal user);
        public Task<EntrantProfileDTO> EditEntrantProfile(ClaimsPrincipal user, EntrantProfileChangeDTO changes, string token);
        public Task<EntrantProfileDTO> GetMyEntntProfile(ClaimsPrincipal user, string token);
        public Task<ManagerProfileDTO> GetMyManagerProfile(ClaimsPrincipal user);
        public Task<ManagerProfileDTO> ChangeMyManagerProfile(ClaimsPrincipal user, ManagerProfileChangeDTO changes);
        public Task<EntrantProfileDTO> ManagerChangeEnrantProfile(Guid userId, EntrantProfileChangeByManagerDTO changes,string token);
        public Task<EntrantProfileDTO> ManagerGetEnrantProfile(Guid userId, string token);
        //public  Task<string> getToken(ClaimsPrincipal user, string? token);
    }
}
