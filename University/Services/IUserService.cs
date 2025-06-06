using MyLib.DTO;
using System.Security.Claims;


namespace University.Services
{
    public interface IUserService
    {
        public Task<TokenResponseDTO> LoginUser(UserLoginDTO user);
        public Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user);
        public Task Logout(string? token, ClaimsPrincipal user);
        public Task<EntrantProfileDTO> EditEntrantProfile(ClaimsPrincipal user, EntrantProfileChangeDTO changes, string token);
        public Task<EntrantProfileDTO> GetMyEntrantProfile(ClaimsPrincipal user, string token);
        public Task<ManagerProfileDTO> GetMyManagerProfile(ClaimsPrincipal user);
        public Task<ManagerProfileDTO> ChangeMyManagerProfile(ClaimsPrincipal user, ManagerProfileChangeDTO changes);
        public Task<EntrantProfileDTO> ManagerChangeEnrantProfile(ClaimsPrincipal user,Guid userId, EntrantProfileChangeByManagerDTO changes,string token);
        public Task<EntrantProfileDTO> ManagerGetEntrantProfile(Guid userId, string token);
        public Task<List<ManagerProfileDTO>> GetManagers(bool? onlyMainManagers);
        public Task<ManagerProfileDTO> AdminCreateManager(AdminCreateManagerDTO create, string token);
        public Task<ManagerProfileDTO> AdminChangeManager(Guid id, AdminChangeManagerDTO change);
        public Task DeleteManager(Guid id, string token);
        public Task<TokenResponseDTO> RefreshToken(RefreshTokenDTO token);

    }
}
