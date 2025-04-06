using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using University.Constants;
using University.Data;
using University.DTO;
using University.Exceptions;

using MyLib.DTO;
using MyLib.Extensions;

namespace University.Services.ServisesImplementations
{
    public class UserServiceImpl : IUserService
    {

        private readonly DataContext _context;
        private readonly IHasherService _hasherService;
        private readonly ITokenService _tokenService;
        public UserServiceImpl(DataContext context, IHasherService hasherService, ITokenService tokenService)
        {
            _context = context;
            _hasherService = hasherService;
            _tokenService = tokenService;
        }

        public async Task<TokenResponseDTO> LoginUser(UserLoginDTO user)
        {
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Email == user.Email);
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Email == user.Email);

            if (foundEntrant != null && _hasherService.CheckPassword(foundEntrant.Password, user.Password))
            {
                List<string> roles = new List<string>();
                roles.Add("Entrant");
                string token = _tokenService.CreateAccessTokenById(foundEntrant.Id, roles);
                var refreshToken = new RefreshTokenDB
                {
                    Id = Guid.NewGuid(),
                    UserID = foundEntrant.Id,
                    Token = _tokenService.GenerateRefreshToken(),
                };
                await _tokenService.HandleTokens(foundEntrant.Id, refreshToken.Id);

                _context.RefreshTokens.Add(refreshToken);
                await _context.SaveChangesAsync();

                return new TokenResponseDTO
                {
                    AccessToken = token,
                    RefreshToken = refreshToken.Token,
                };
            }
            else if (foundManager != null && _hasherService.CheckPassword(foundManager.Password, user.Password))
            {
                List<string> roles = new List<string>();
                roles.Add("Manager");
                if( foundManager.IsMain == true)
                {
                    roles.Add("MainManager");
                }
                if (await _context.Admins.FirstOrDefaultAsync(m => m.Id == foundManager.Id) != null)
                {
                    roles.Add("Admin");
                }
                string token = _tokenService.CreateAccessTokenById(foundEntrant.Id, roles);
                var refreshToken = new RefreshTokenDB
                {
                    Id = Guid.NewGuid(),
                    UserID = foundEntrant.Id,
                    Token = _tokenService.GenerateRefreshToken(),
                };
                await _tokenService.HandleTokens(foundEntrant.Id, refreshToken.Id);

                _context.RefreshTokens.Add(refreshToken);
                await _context.SaveChangesAsync();

                return new TokenResponseDTO
                {
                    AccessToken = token,
                    RefreshToken = refreshToken.Token,
                };
            }
            
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
            
        }

        public async Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user)
        {
            await CheckEmailIfUsed(user.Email);
            EntrantDB newEntrant = new EntrantDB
            {
                Id = Guid.NewGuid(),
                Name = user.Name,
                Email = user.Email,
                Password = _hasherService.HashPassword(user.Password),
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                Citizenship = user.Citizenship,
                PhoneNumber = user.PhoneNumber

            };
            _context.Entrants.Add(newEntrant);
            
            var refreshToken = new RefreshTokenDB
            {
                Id = Guid.NewGuid(),
                UserID = newEntrant.Id,
                Token = _tokenService.GenerateRefreshToken(),
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            List<string> roles = new List<string>();
            roles.Add("Entrant");

            string token = _tokenService.CreateAccessTokenById(newEntrant.Id, roles);

            return new TokenResponseDTO
            {
                AccessToken = token,
                RefreshToken = refreshToken.Token,
            };
        }

        public async Task Logout(string? token, ClaimsPrincipal user)
        {
            if (token == null || await _context.BlacklistTokens.FindAsync(token) != null)
                throw new UnauthorizedAccessException();

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                throw new UnauthorizedAccessException();

            var blacklistToken = new BlacklistTokenDB
            {
                Token = token
            };

            await _tokenService.HandleTokens(new Guid(userId), Guid.Empty);

            _context.BlacklistTokens.Add(blacklistToken);
            await _context.SaveChangesAsync();
        }
        public async Task<EntrantProfileDTO> EditEntrantProfile(ClaimsPrincipal user, EntrantProfileChangeDTO changes)
        {
            var entrantId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (entrantId == null)
                throw new UnauthorizedAccessException();
            
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == new Guid(entrantId));
            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email); foundEntrant.Email = changes.Email; }
            if (changes.Password != null) { foundEntrant.Password = _hasherService.HashPassword(changes.Password); }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();
            return (foundEntrant.ToEntrantProfileDTO(null,null)); // добавить доки 
        }

        public async Task<EntrantProfileDTO> GetMyEntntProfile(ClaimsPrincipal user)
        {
            var entrantId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (entrantId == null)
                throw new UnauthorizedAccessException();
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == new Guid(entrantId));
            return (foundEntrant.ToEntrantProfileDTO(null, null)); // добавить доки 
        }
        public async Task<ManagerProfileDTO> GetMyManagerProfile(ClaimsPrincipal user)
        {
            var managerId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (managerId == null)
                throw new UnauthorizedAccessException();
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == new Guid(managerId));
            return (foundManager.ToManagerProfileDTO()); 
        }


        public async Task<ManagerProfileDTO> ChangeMyManagerProfile(ClaimsPrincipal user, ManagerProfileChangeDTO changes)
        {
            var managerId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (managerId == null)
                throw new UnauthorizedAccessException();
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == new Guid(managerId));
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email);  foundManager.Email = changes.Email; }
            if (changes.Name != null) { foundManager.Name = changes.Name; }
            if (changes.Password != null) { foundManager.Password = _hasherService.HashPassword(changes.Password); }
            await _context.SaveChangesAsync();

            return (foundManager.ToManagerProfileDTO());
        }

        

        public async Task<EntrantProfileDTO> ManagerChangeEnrantProfile(Guid userId, EntrantProfileChangeByManagerDTO changes)
        {


            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == userId);
            if (foundEntrant == null) { throw new CredentialsException(ErrorTitles.INVALID_ACTION, ErrorMessages.KEY_NOT_FOUND);  }

            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email);  foundEntrant.Email = changes.Email; }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();

            return (foundEntrant.ToEntrantProfileDTO(null, null)); // добавить доки 
        }

        private async Task CheckEmailIfUsed(string email)
        {
            var foundEntrantByEmail = await _context.Entrants.FirstOrDefaultAsync(u => u.Email == email);
            var foundMangerByEmail = await _context.Managers.FirstOrDefaultAsync(u => u.Email == email);

            if (foundEntrantByEmail != null || foundMangerByEmail != null)
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EMAIL_IS_ALREADY_USED);
        }
    }
}
